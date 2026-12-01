using Microsoft.EntityFrameworkCore;
using TravelAgency.App.Server.Auth;
using TravelAgency.App.Server.Data;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;
using TravelAgency.Shared.Models;

namespace TravelAgency.App.Server.Services;

/// <summary>
/// Booking workflow: Pending -> Confirmed -> Paid (or Cancelled).
/// All status changes happen here, never in endpoints or the GUI.
/// </summary>
public class BookingService
{
    // One booking change at a time: protects the places counter from overbooking.
    private static readonly SemaphoreSlim Gate = new(1, 1);

    private readonly AppDbContext _db;
    private readonly NumberingService _numbering;
    private readonly AuthService _auth;
    private readonly DocumentService _documents;

    public BookingService(AppDbContext db, NumberingService numbering, AuthService auth, DocumentService documents)
    {
        _db = db;
        _numbering = numbering;
        _auth = auth;
        _documents = documents;
    }

    // ---------- queries ----------

    public async Task<List<BookingDto>> ListAsync(TokenInfo caller, BookingStatus? status)
    {
        var q = BaseQuery();
        if (caller.Role == UserRole.Client) q = q.Where(b => b.ClientId == caller.ClientId);
        if (status != null) q = q.Where(b => b.Status == status);
        var list = await q.ToListAsync();
        return list.OrderByDescending(b => b.CreatedAt).Select(ToDto).ToList();
    }

    public async Task<BookingDto> GetAsync(TokenInfo caller, int id)
    {
        var booking = await LoadAsync(id);
        EnsureCanSee(caller, booking);
        return ToDto(booking);
    }

    /// <summary>Used by PaymentService / endpoints to check ownership before reading payments.</summary>
    public async Task EnsureCanSeeAsync(TokenInfo caller, int bookingId)
        => EnsureCanSee(caller, await LoadAsync(bookingId));

    // ---------- commands ----------

    /// <summary>Client request: creates a Pending booking. Places are NOT taken yet (done at confirmation).</summary>
    public async Task<BookingDto> CreateByClientAsync(TokenInfo caller, CreateBookingRequest req)
    {
        if (caller.ClientId is not int clientId) throw ServiceException.Forbidden();
        var offer = await GetBookableOfferAsync(req.OfferId, req.NbPeople);

        await Gate.WaitAsync();
        try
        {
            var booking = new Booking
            {
                Reference = await _numbering.NextBookingReferenceAsync(),
                ClientId = clientId,
                OfferId = offer.Id,
                NbPeople = req.NbPeople,
                TotalAmount = offer.PricePerPerson * req.NbPeople,
                Status = BookingStatus.Pending,
                Source = BookingSource.Client,
                CreatedAt = DateTime.Now
            };
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            return ToDto(await LoadAsync(booking.Id));
        }
        finally { Gate.Release(); }
    }

    /// <summary>Agency books for a client (existing, or created on the spot). Starts directly Confirmed.</summary>
    public async Task<BookingDto> CreateForClientAsync(AgencyCreateBookingRequest req)
    {
        if (req.NbPeople < 1) throw new ServiceException("Number of people must be at least 1.");

        await Gate.WaitAsync();
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var offer = await GetBookableOfferAsync(req.OfferId, req.NbPeople);

            int clientId;
            if (req.ClientId is int existing)
            {
                if (!await _db.Clients.AnyAsync(c => c.Id == existing)) throw ServiceException.NotFound("Client");
                clientId = existing;
            }
            else if (req.NewClient is { } n)
            {
                if (string.IsNullOrWhiteSpace(n.Name) || string.IsNullOrWhiteSpace(n.TempUsername) || string.IsNullOrWhiteSpace(n.TempPassword))
                    throw new ServiceException("New client: name, username and password are required.");
                if (await _db.Users.AnyAsync(u => u.Username == n.TempUsername))
                    throw new ServiceException("This username is already taken.", 409);
                var client = await _auth.CreateClientAccountAsync(n.TempUsername, n.TempPassword, n.Name, n.Phone, n.Email, n.PassportNo);
                clientId = client.Id;
            }
            else throw new ServiceException("Give either an existing client or the new client's details.");

            offer.PlacesAvailable -= req.NbPeople;
            var booking = new Booking
            {
                Reference = await _numbering.NextBookingReferenceAsync(),
                ClientId = clientId,
                OfferId = offer.Id,
                NbPeople = req.NbPeople,
                TotalAmount = offer.PricePerPerson * req.NbPeople,
                Status = BookingStatus.Confirmed,
                Source = BookingSource.Agency,
                CreatedAt = DateTime.Now
            };
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            await _documents.CreateInvoiceAsync(booking.Id);
            await tx.CommitAsync();
            return ToDto(await LoadAsync(booking.Id));
        }
        finally { Gate.Release(); }
    }

    /// <summary>Pending -> Confirmed: re-checks places, takes them, generates the invoice.</summary>
    public async Task<BookingDto> ConfirmAsync(int id)
    {
        await Gate.WaitAsync();
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var booking = await LoadAsync(id);
            if (booking.Status != BookingStatus.Pending)
                throw new ServiceException($"Only a Pending booking can be confirmed (this one is {booking.Status}).", 409);

            var offer = booking.Offer!;
            if (!offer.IsActive) throw new ServiceException("This offer is no longer active.");
            if (offer.PlacesAvailable < booking.NbPeople)
                throw new ServiceException($"Not enough places: {offer.PlacesAvailable} left, {booking.NbPeople} requested.", 409);

            offer.PlacesAvailable -= booking.NbPeople;
            booking.Status = BookingStatus.Confirmed;
            await _db.SaveChangesAsync();

            await _documents.CreateInvoiceAsync(booking.Id);
            await tx.CommitAsync();
            return ToDto(booking);
        }
        finally { Gate.Release(); }
    }

    /// <summary>Cancels a Pending or Confirmed booking. Refunds are handled outside the app; records are kept.</summary>
    public async Task<BookingDto> CancelAsync(int id)
    {
        await Gate.WaitAsync();
        try
        {
            var booking = await LoadAsync(id);
            if (booking.Status is not (BookingStatus.Pending or BookingStatus.Confirmed))
                throw new ServiceException($"A {booking.Status} booking cannot be cancelled.", 409);

            // Places were only taken when the booking was confirmed.
            if (booking.Status == BookingStatus.Confirmed)
                booking.Offer!.PlacesAvailable += booking.NbPeople;

            booking.Status = BookingStatus.Cancelled;
            await _db.SaveChangesAsync();
            return ToDto(booking);
        }
        finally { Gate.Release(); }
    }

    // ---------- helpers ----------

    private async Task<Offer> GetBookableOfferAsync(int offerId, int nbPeople)
    {
        if (nbPeople < 1) throw new ServiceException("Number of people must be at least 1.");
        var offer = await _db.Offers.FirstOrDefaultAsync(o => o.Id == offerId) ?? throw ServiceException.NotFound("Offer");
        if (!offer.IsActive) throw new ServiceException("This offer is no longer available.");
        if (offer.PlacesAvailable < nbPeople)
            throw new ServiceException($"Not enough places: {offer.PlacesAvailable} left.", 409);
        return offer;
    }

    private IQueryable<Booking> BaseQuery() => _db.Bookings
        .Include(b => b.Client).Include(b => b.Offer).Include(b => b.Payments);

    private async Task<Booking> LoadAsync(int id)
        => await BaseQuery().FirstOrDefaultAsync(b => b.Id == id) ?? throw ServiceException.NotFound("Booking");

    private static void EnsureCanSee(TokenInfo caller, Booking b)
    {
        // A client only ever sees his own bookings (checked here on the server).
        if (caller.Role == UserRole.Client && b.ClientId != caller.ClientId)
            throw ServiceException.Forbidden();
    }

    public static BookingDto ToDto(Booking b)
    {
        var paid = b.Payments.Sum(p => p.Amount);
        return new BookingDto(b.Id, b.Reference, b.ClientId, b.Client?.Name ?? "", b.OfferId, b.Offer?.Title ?? "",
            b.NbPeople, b.TotalAmount, paid, b.TotalAmount - paid, b.Status, b.Source, b.CreatedAt);
    }
}

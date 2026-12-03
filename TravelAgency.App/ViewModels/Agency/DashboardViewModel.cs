using System.Collections.ObjectModel;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.ViewModels.Agency;

public class DashboardViewModel : ViewModelBase
{
    private int _totalClients;
    private int _activeOffers;
    private int _pendingBookings;
    private decimal _totalRevenue;
    private decimal _unpaidBalance;

    public int TotalClients
    {
        get => _totalClients;
        set => SetProperty(ref _totalClients, value);
    }

    public int ActiveOffers
    {
        get => _activeOffers;
        set => SetProperty(ref _activeOffers, value);
    }

    public int PendingBookings
    {
        get => _pendingBookings;
        set => SetProperty(ref _pendingBookings, value);
    }

    public decimal TotalRevenue
    {
        get => _totalRevenue;
        set => SetProperty(ref _totalRevenue, value);
    }

    public decimal UnpaidBalance
    {
        get => _unpaidBalance;
        set => SetProperty(ref _unpaidBalance, value);
    }

    public ObservableCollection<BookingDto> RecentBookings { get; } = new();

    public RelayCommand RefreshCommand { get; }

    public DashboardViewModel()
    {
        RefreshCommand = new RelayCommand(LoadSampleStats);
        LoadSampleStats();
    }

    private void LoadSampleStats()
    {
        // TODO: Remplacer par DashboardApiService.GetStatsAsync() (Membre 4)
        TotalClients = 24;
        ActiveOffers = 9;
        PendingBookings = 4;
        TotalRevenue = 1450000;
        UnpaidBalance = 320000;

        RecentBookings.Clear();
        RecentBookings.Add(new BookingDto
        {
            Id = 1,
            Reference = "RES-2026-0001",
            ClientName = "Jean Dupont",
            OfferTitle = "Kribi Beach Weekend",
            NbPeople = 2,
            TotalAmount = 170000,
            Status = BookingStatus.Confirmed
        });
        RecentBookings.Add(new BookingDto
        {
            Id = 2,
            Reference = "RES-2026-0002",
            ClientName = "Marie Claire",
            OfferTitle = "Yaounde - Douala Express Flight",
            NbPeople = 1,
            TotalAmount = 65000,
            Status = BookingStatus.Pending
        });
    }
}
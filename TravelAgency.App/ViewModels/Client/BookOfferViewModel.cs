using TravelAgency.Shared.Dtos;

namespace TravelAgency.App.ViewModels.Client;

public class BookOfferViewModel : ViewModelBase
{
    private int _nbPeople = 1;
    private string _errorMessage = string.Empty;

    public OfferDto Offer { get; }

    public int NbPeople
    {
        get => _nbPeople;
        set
        {
            if (SetProperty(ref _nbPeople, value))
            {
                OnPropertyChanged(nameof(EstimatedTotal));
                ConfirmCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public decimal EstimatedTotal => NbPeople > 0 ? Offer.PricePerPerson * NbPeople : 0;

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsConfirmed { get; private set; }

    public RelayCommand ConfirmCommand { get; }

    public BookOfferViewModel(OfferDto offer)
    {
        Offer = offer;
        ConfirmCommand = new RelayCommand(ExecuteConfirm, CanConfirm);
    }

    private bool CanConfirm()
    {
        return NbPeople >= 1 && NbPeople <= Offer.PlacesAvailable;
    }

    private void ExecuteConfirm()
    {
        if (NbPeople < 1 || NbPeople > Offer.PlacesAvailable)
        {
            ErrorMessage = $"Please choose between 1 and {Offer.PlacesAvailable} people.";
            return;
        }

        // TODO: Appeler BookingApiService.CreateBookingAsync(new CreateBookingRequest { OfferId = Offer.Id, NbPeople = NbPeople }) (Membre 1)
        IsConfirmed = true;
    }
}
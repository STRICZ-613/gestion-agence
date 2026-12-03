using System;
using System.Collections.ObjectModel;
using System.Windows;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.ViewModels.Agency;

public class PaymentsViewModel : ViewModelBase
{
    private int _bookingId = 1;
    private decimal _amount = 85000;
    private PaymentMethod _selectedMethod = PaymentMethod.Cash;

    public ObservableCollection<PaymentDto> Payments { get; } = new();
    public PaymentMethod[] PaymentMethods { get; } = Enum.GetValues<PaymentMethod>();

    public int BookingId
    {
        get => _bookingId;
        set => SetProperty(ref _bookingId, value);
    }

    public decimal Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public PaymentMethod SelectedMethod
    {
        get => _selectedMethod;
        set => SetProperty(ref _selectedMethod, value);
    }

    public RelayCommand RecordPaymentCommand { get; }

    public PaymentsViewModel()
    {
        RecordPaymentCommand = new RelayCommand(ExecuteRecordPayment, () => BookingId > 0 && Amount > 0);
        Payments.Add(new PaymentDto
        {
            Id = 1,
            BookingId = 1,
            Amount = 85000,
            Method = PaymentMethod.Cash,
            PaidAt = DateTime.Today.AddDays(-1)
        });
    }

    private void ExecuteRecordPayment()
    {
        // TODO: Appeler PaymentApiService.CreatePaymentAsync(...) (Membre 1) -> génère le reçu côté serveur (Membre 2)
        Payments.Add(new PaymentDto
        {
            Id = Payments.Count + 1,
            BookingId = BookingId,
            Amount = Amount,
            Method = SelectedMethod,
            PaidAt = DateTime.Now
        });

        MessageBox.Show(
            $"Payment of {Amount:N0} XAF recorded for booking #{BookingId}.",
            "Payment Recorded",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
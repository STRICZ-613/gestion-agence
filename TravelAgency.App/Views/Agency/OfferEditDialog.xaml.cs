using System;
using System.Windows;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Views.Agency;

public partial class OfferEditDialog : Window
{
    private readonly OfferDto _offer;

    public OfferEditDialog(OfferDto offer, bool isNew)
    {
        InitializeComponent();
        _offer = offer;
        DataContext = _offer;
        DialogTitle.Text = isNew ? "New Offer" : "Edit Offer";
        TypeCombo.ItemsSource = Enum.GetValues(typeof(OfferType));
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_offer.Title) || string.IsNullOrWhiteSpace(_offer.Destination))
        {
            MessageBox.Show("Title and destination are required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
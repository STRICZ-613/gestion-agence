using System.Windows;
using TravelAgency.Shared.Dtos;

namespace TravelAgency.App.Views.Agency;

public partial class ClientEditDialog : Window
{
    private readonly ClientDto _client;

    public ClientEditDialog(ClientDto client)
    {
        InitializeComponent();
        _client = client;
        DataContext = _client;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_client.Name))
        {
            MessageBox.Show("Client name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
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
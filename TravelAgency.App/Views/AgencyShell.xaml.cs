using System.Windows;
using System.Windows.Controls;
using TravelAgency.App.Views.Agency;

namespace TravelAgency.App.Views;

public partial class AgencyShell : Window
{
    public AgencyShell()
    {
        InitializeComponent();
        MainContent.Content = new DashboardView();
    }

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string section)
        {
            return;
        }

        HeaderTitle.Text = section;

        MainContent.Content = section switch
        {
            "Dashboard" => new DashboardView(),
            "Offers" => new OffersView(),
            "Clients" => new ClientsView(),
            "Bookings" => new BookingsView(),
            "Payments" => new PaymentsView(),
            "Documents" => new DocumentsView(),
            _ => new TextBlock
            {
                Text = $"{section} view placeholder",
                Style = (Style)FindResource("MutedTextStyle"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
    }

    private void SignOut_Click(object sender, RoutedEventArgs e)
    {
        var login = new LoginWindow();
        login.Show();
        Close();
    }
}
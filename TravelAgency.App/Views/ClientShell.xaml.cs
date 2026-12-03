using System.Windows;
using System.Windows.Controls;
using TravelAgency.App.Views.Client;

namespace TravelAgency.App.Views;

public partial class ClientShell : Window
{
    public ClientShell()
    {
        InitializeComponent();
        MainContent.Content = new OffersBrowseView();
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
            "Browse Offers" => new OffersBrowseView(),
            "My Bookings" => new MyBookingsView(),
            "Inbox & Documents" => new InboxView(),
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
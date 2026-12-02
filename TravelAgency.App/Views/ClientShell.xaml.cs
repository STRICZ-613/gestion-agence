using System.Windows;
using System.Windows.Controls;

namespace TravelAgency.App.Views;

public partial class ClientShell : Window
{
    public ClientShell()
    {
        InitializeComponent();
    }

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string section)
        {
            return;
        }

        HeaderTitle.Text = section;

        // TODO (Phase 2-4): Remplacer le placeholder par OffersBrowseView, MyBookingsView, InboxView
        MainContent.Content = new TextBlock
        {
            Text = $"{section} view placeholder",
            Style = (Style)FindResource("MutedTextStyle"),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    private void SignOut_Click(object sender, RoutedEventArgs e)
    {
        var login = new LoginWindow();
        login.Show();
        Close();
    }
}
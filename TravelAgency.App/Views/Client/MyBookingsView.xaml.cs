using System.Windows.Controls;
using TravelAgency.App.ViewModels.Client;

namespace TravelAgency.App.Views.Client;

public partial class MyBookingsView : UserControl
{
    public MyBookingsView()
    {
        InitializeComponent();
        DataContext = new MyBookingsViewModel();
    }
}
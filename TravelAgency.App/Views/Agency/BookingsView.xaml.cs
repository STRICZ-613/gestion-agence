using System.Windows.Controls;
using TravelAgency.App.ViewModels.Agency;

namespace TravelAgency.App.Views.Agency;

public partial class BookingsView : UserControl
{
    public BookingsView()
    {
        InitializeComponent();
        DataContext = new BookingsViewModel();
    }
}
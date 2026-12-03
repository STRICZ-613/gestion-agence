using System.Windows.Controls;
using TravelAgency.App.ViewModels.Agency;

namespace TravelAgency.App.Views.Agency;

public partial class OffersView : UserControl
{
    public OffersView()
    {
        InitializeComponent();
        DataContext = new OffersViewModel();
    }
}
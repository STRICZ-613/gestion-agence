using System.Windows.Controls;
using TravelAgency.App.ViewModels.Client;

namespace TravelAgency.App.Views.Client;

public partial class OffersBrowseView : UserControl
{
    public OffersBrowseView()
    {
        InitializeComponent();
        DataContext = new OffersBrowseViewModel();
    }
}
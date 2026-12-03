using System.Windows.Controls;
using TravelAgency.App.ViewModels.Client;

namespace TravelAgency.App.Views.Client;

public partial class InboxView : UserControl
{
    public InboxView()
    {
        InitializeComponent();
        DataContext = new InboxViewModel();
    }
}
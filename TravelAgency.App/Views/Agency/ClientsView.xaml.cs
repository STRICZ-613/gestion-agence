using System.Windows.Controls;
using TravelAgency.App.ViewModels.Agency;

namespace TravelAgency.App.Views.Agency;

public partial class ClientsView : UserControl
{
    public ClientsView()
    {
        InitializeComponent();
        DataContext = new ClientsViewModel();
    }
}
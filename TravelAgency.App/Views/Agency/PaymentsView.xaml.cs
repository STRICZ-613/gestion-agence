using System.Windows.Controls;
using TravelAgency.App.ViewModels.Agency;

namespace TravelAgency.App.Views.Agency;

public partial class PaymentsView : UserControl
{
    public PaymentsView()
    {
        InitializeComponent();
        DataContext = new PaymentsViewModel();
    }
}
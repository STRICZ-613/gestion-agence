using System.Windows.Controls;
using TravelAgency.App.ViewModels.Agency;

namespace TravelAgency.App.Views.Agency;

public partial class DocumentsView : UserControl
{
    public DocumentsView()
    {
        InitializeComponent();
        DataContext = new DocumentsViewModel();
    }
}
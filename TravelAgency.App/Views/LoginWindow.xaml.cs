using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TravelAgency.App.ViewModels;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow()
    {
        InitializeComponent();
        _viewModel = new LoginViewModel();
        DataContext = _viewModel;
    }

    private void ClientRole_Checked(object sender, RoutedEventArgs e)
    {
        if (_viewModel is not null)
        {
            _viewModel.SelectedRole = UserRole.Client;
        }
    }

    private void AgencyRole_Checked(object sender, RoutedEventArgs e)
    {
        if (_viewModel is not null)
        {
            _viewModel.SelectedRole = UserRole.Agency;
        }
    }

    private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox passwordBox)
        {
            _viewModel.Password = passwordBox.Password;
        }
    }

    private void RegisterLink_Click(object sender, MouseButtonEventArgs e)
    {
        MessageBox.Show(
            "Client registration dialog will be connected here.",
            "Register",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    public void OpenTargetShell(UserRole role)
    {
        Window nextWindow = role == UserRole.Agency
            ? new AgencyShell()
            : new ClientShell();

        nextWindow.Show();
        Close();
    }
}
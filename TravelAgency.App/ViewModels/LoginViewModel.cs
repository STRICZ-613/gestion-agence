using TravelAgency.Shared.Enums;

namespace TravelAgency.App.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private UserRole _selectedRole = UserRole.Client;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _serverAddress = "http://localhost:5000";
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    public UserRole SelectedRole
    {
        get => _selectedRole;
        set
        {
            if (SetProperty(ref _selectedRole, value))
            {
                OnPropertyChanged(nameof(IsClientRole));
                OnPropertyChanged(nameof(IsAgencyRole));
            }
        }
    }

    public bool IsClientRole => SelectedRole == UserRole.Client;
    public bool IsAgencyRole => SelectedRole == UserRole.Agency;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ServerAddress
    {
        get => _serverAddress;
        set => SetProperty(ref _serverAddress, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public RelayCommand LoginCommand { get; }

    public LoginViewModel()
    {
        LoginCommand = new RelayCommand(ExecuteLogin, CanExecuteLogin);
    }

    private bool CanExecuteLogin()
    {
        return !IsBusy
               && !string.IsNullOrWhiteSpace(Username)
               && !string.IsNullOrWhiteSpace(Password);
    }

    private void ExecuteLogin()
    {
        ErrorMessage = string.Empty;
        IsBusy = true;

        try
        {
            // TODO: Brancher ServerHost.Start(...) (si Agency) et AuthApiService (Membre 1)
            ErrorMessage = $"Mode test UI : connexion {SelectedRole} pour '{Username}'.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
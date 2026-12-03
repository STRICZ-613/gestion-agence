using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using TravelAgency.App.Views.Agency;
using TravelAgency.Shared.Dtos;

namespace TravelAgency.App.ViewModels.Agency;

public class ClientsViewModel : ViewModelBase
{
    private readonly ObservableCollection<ClientDto> _allClients = new();
    private string _searchText = string.Empty;
    private ClientDto? _selectedClient;

    public ObservableCollection<ClientDto> FilteredClients { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilter();
            }
        }
    }

    public ClientDto? SelectedClient
    {
        get => _selectedClient;
        set
        {
            if (SetProperty(ref _selectedClient, value))
            {
                EditClientCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand EditClientCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public ClientsViewModel()
    {
        EditClientCommand = new RelayCommand(ExecuteEditClient, () => SelectedClient is not null);
        RefreshCommand = new RelayCommand(LoadSampleClients);

        LoadSampleClients();
    }

    private void LoadSampleClients()
    {
        _allClients.Clear();

        // TODO: Remplacer par ClientApiService.GetClientsAsync() (Membre 4)
        _allClients.Add(new ClientDto
        {
            Id = 1,
            Name = "Jean Dupont",
            Phone = "+237 670 00 00 01",
            Email = "jean.dupont@example.com",
            PassportNo = "CM123456"
        });

        _allClients.Add(new ClientDto
        {
            Id = 2,
            Name = "Marie Claire",
            Phone = "+237 690 00 00 02",
            Email = "marie.claire@example.com",
            PassportNo = "CM654321"
        });

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        FilteredClients.Clear();

        var query = _allClients.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(c =>
                c.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var client in query)
        {
            FilteredClients.Add(client);
        }
    }

    private void ExecuteEditClient()
    {
        if (SelectedClient is null)
        {
            return;
        }

        var dialog = new ClientEditDialog(SelectedClient)
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            // TODO: Appeler ClientApiService.UpdateClientAsync(SelectedClient.Id, SelectedClient) (Membre 4)
            ApplyFilter();
        }
    }
}
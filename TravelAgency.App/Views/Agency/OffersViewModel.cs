using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using TravelAgency.App.Views.Agency;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.ViewModels.Agency;

public class OffersViewModel : ViewModelBase
{
    private readonly ObservableCollection<OfferDto> _allOffers = new();
    private string _searchText = string.Empty;
    private OfferDto? _selectedOffer;

    public ObservableCollection<OfferDto> FilteredOffers { get; } = new();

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

    public OfferDto? SelectedOffer
    {
        get => _selectedOffer;
        set
        {
            if (SetProperty(ref _selectedOffer, value))
            {
                EditOfferCommand.RaiseCanExecuteChanged();
                DeleteOfferCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand AddOfferCommand { get; }
    public RelayCommand EditOfferCommand { get; }
    public RelayCommand DeleteOfferCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public OffersViewModel()
    {
        AddOfferCommand = new RelayCommand(ExecuteAddOffer);
        EditOfferCommand = new RelayCommand(ExecuteEditOffer, () => SelectedOffer is not null);
        DeleteOfferCommand = new RelayCommand(ExecuteDeleteOffer, () => SelectedOffer is not null);
        RefreshCommand = new RelayCommand(LoadSampleOffers);

        LoadSampleOffers();
    }

    private void LoadSampleOffers()
    {
        _allOffers.Clear();

        // TODO: Remplacer par OfferApiService.GetOffersAsync() (Membre 4)
        _allOffers.Add(new OfferDto
        {
            Id = 1,
            Title = "Kribi Beach Weekend",
            Type = OfferType.Package,
            Destination = "Kribi, Cameroon",
            Description = "3 days / 2 nights hotel + transport + beach tour.",
            PricePerPerson = 85000,
            PlacesAvailable = 12,
            StartDate = DateTime.Today.AddDays(10),
            EndDate = DateTime.Today.AddDays(13),
            IsActive = true
        });

        _allOffers.Add(new OfferDto
        {
            Id = 2,
            Title = "Yaounde - Douala Express Flight",
            Type = OfferType.Flight,
            Destination = "Douala, Cameroon",
            Description = "Direct round-trip flight with cabin luggage included.",
            PricePerPerson = 65000,
            PlacesAvailable = 6,
            StartDate = DateTime.Today.AddDays(5),
            EndDate = DateTime.Today.AddDays(7),
            IsActive = true
        });

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        FilteredOffers.Clear();

        var query = _allOffers.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(o =>
                o.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                o.Destination.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var offer in query)
        {
            FilteredOffers.Add(offer);
        }
    }

    private void ExecuteAddOffer()
    {
        var newOffer = new OfferDto
        {
            Type = OfferType.Package,
            StartDate = DateTime.Today.AddDays(7),
            EndDate = DateTime.Today.AddDays(10),
            PlacesAvailable = 10,
            IsActive = true
        };

        var dialog = new OfferEditDialog(newOffer, isNew: true)
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            // TODO: Appeler OfferApiService.CreateOfferAsync(newOffer) (Membre 4)
            newOffer.Id = _allOffers.Count + 1;
            _allOffers.Add(newOffer);
            ApplyFilter();
        }
    }

    private void ExecuteEditOffer()
    {
        if (SelectedOffer is null)
        {
            return;
        }

        var dialog = new OfferEditDialog(SelectedOffer, isNew: false)
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            // TODO: Appeler OfferApiService.UpdateOfferAsync(SelectedOffer) (Membre 4)
            ApplyFilter();
        }
    }

    private void ExecuteDeleteOffer()
    {
        if (SelectedOffer is null)
        {
            return;
        }

        var confirm = MessageBox.Show(
            $"Delete offer '{SelectedOffer.Title}'?",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm == MessageBoxResult.Yes)
        {
            // TODO: Appeler OfferApiService.DeleteOfferAsync(SelectedOffer.Id) (Membre 4)
            _allOffers.Remove(SelectedOffer);
            ApplyFilter();
        }
    }
}
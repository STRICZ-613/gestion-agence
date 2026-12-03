using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using TravelAgency.App.Views.Client;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.ViewModels.Client;

public class OffersBrowseViewModel : ViewModelBase
{
    private readonly ObservableCollection<OfferDto> _allOffers = new();
    private string _searchText = string.Empty;
    private string _selectedType = "All";
    private OfferDto? _selectedOffer;

    public ObservableCollection<OfferDto> FilteredOffers { get; } = new();

    public string[] OfferTypes { get; } = { "All", "Flight", "Hotel", "Package", "Tour" };

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilters();
            }
        }
    }

    public string SelectedType
    {
        get => _selectedType;
        set
        {
            if (SetProperty(ref _selectedType, value))
            {
                ApplyFilters();
            }
        }
    }

    public OfferDto? SelectedOffer
    {
        get => _selectedOffer;
        set => SetProperty(ref _selectedOffer, value);
    }

    public RelayCommand BookOfferCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public OffersBrowseViewModel()
    {
        BookOfferCommand = new RelayCommand(ExecuteBookOffer, param => param is OfferDto offer && offer.PlacesAvailable > 0);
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

        _allOffers.Add(new OfferDto
        {
            Id = 3,
            Title = "Mount Cameroon Guided Hike",
            Type = OfferType.Tour,
            Destination = "Buea, Cameroon",
            Description = "Guided 2-day expedition with camping gear and meals.",
            PricePerPerson = 55000,
            PlacesAvailable = 8,
            StartDate = DateTime.Today.AddDays(18),
            EndDate = DateTime.Today.AddDays(20),
            IsActive = true
        });

        ApplyFilters();
    }

    private void ApplyFilters()
    {
        FilteredOffers.Clear();

        var query = _allOffers.Where(o => o.IsActive);

        if (!string.IsNullOrWhiteSpace(SelectedType) && SelectedType != "All")
        {
            query = query.Where(o => o.Type.ToString().Equals(SelectedType, StringComparison.OrdinalIgnoreCase));
        }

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

    private void ExecuteBookOffer(object? parameter)
    {
        if (parameter is not OfferDto offer)
        {
            return;
        }

        var dialog = new BookOfferDialog(offer)
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            MessageBox.Show(
                $"Booking request sent for '{offer.Title}' (Pending agency confirmation).",
                "Booking Requested",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
using System;
using System.Collections.ObjectModel;
using System.Windows;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.ViewModels.Agency;

public class DocumentsViewModel : ViewModelBase
{
    private DocumentDto? _selectedDocument;

    public ObservableCollection<DocumentDto> Documents { get; } = new();

    public DocumentDto? SelectedDocument
    {
        get => _selectedDocument;
        set
        {
            if (SetProperty(ref _selectedDocument, value))
            {
                OpenPdfCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand OpenPdfCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public DocumentsViewModel()
    {
        OpenPdfCommand = new RelayCommand(ExecuteOpenPdf, () => SelectedDocument is not null);
        RefreshCommand = new RelayCommand(LoadSampleDocuments);
        LoadSampleDocuments();
    }

    private void LoadSampleDocuments()
    {
        Documents.Clear();
        // TODO: Remplacer par DocumentApiService.GetDocumentsAsync() (Membre 2)
        Documents.Add(new DocumentDto
        {
            Id = 1,
            Number = "FAC-2026-0001",
            Type = DocumentType.Invoice,
            Amount = 170000,
            IssuedAt = DateTime.Today.AddDays(-1)
        });
        Documents.Add(new DocumentDto
        {
            Id = 2,
            Number = "REC-2026-0001",
            Type = DocumentType.Receipt,
            Amount = 85000,
            IssuedAt = DateTime.Today
        });
    }

    private void ExecuteOpenPdf()
    {
        if (SelectedDocument is null)
        {
            return;
        }

        // TODO: Appeler DocumentApiService.DownloadPdfAsync(SelectedDocument.Id) (Membre 2)
        MessageBox.Show(
            $"Open/download PDF for {SelectedDocument.Number}.",
            "Document PDF",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
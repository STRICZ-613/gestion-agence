using System;
using System.Collections.ObjectModel;
using System.Windows;
using TravelAgency.Shared.Dtos;
using TravelAgency.Shared.Enums;

namespace TravelAgency.App.ViewModels.Client;

public class InboxViewModel : ViewModelBase
{
    private MessageDto? _selectedMessage;
    private DocumentDto? _selectedDocument;

    public ObservableCollection<MessageDto> Messages { get; } = new();
    public ObservableCollection<DocumentDto> Documents { get; } = new();

    public MessageDto? SelectedMessage
    {
        get => _selectedMessage;
        set => SetProperty(ref _selectedMessage, value);
    }

    public DocumentDto? SelectedDocument
    {
        get => _selectedDocument;
        set
        {
            if (SetProperty(ref _selectedDocument, value))
            {
                DownloadPdfCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand RefreshCommand { get; }
    public RelayCommand DownloadPdfCommand { get; }

    public InboxViewModel()
    {
        RefreshCommand = new RelayCommand(LoadSampleInbox);
        DownloadPdfCommand = new RelayCommand(ExecuteDownloadPdf, () => SelectedDocument is not null);

        LoadSampleInbox();
    }

    private void LoadSampleInbox()
    {
        Messages.Clear();
        Documents.Clear();

        // TODO: Remplacer par MessageApiService et DocumentApiService (Membre 2)
        Messages.Add(new MessageDto
        {
            Id = 1,
            FromAgency = true,
            Content = "Your booking RES-2026-0001 has been confirmed. Invoice FAC-2026-0001 is attached.",
            SentAt = DateTime.Now.AddHours(-2),
            IsRead = false,
            DocumentId = 1
        });

        Documents.Add(new DocumentDto
        {
            Id = 1,
            Number = "FAC-2026-0001",
            Type = DocumentType.Invoice,
            Amount = 170000,
            IssuedAt = DateTime.Now.AddHours(-2)
        });
    }

    private void ExecuteDownloadPdf()
    {
        if (SelectedDocument is null)
        {
            return;
        }

        // TODO: Appeler DocumentApiService.DownloadPdfAsync(SelectedDocument.Id) (Membre 2)
        MessageBox.Show(
            $"PDF download requested for {SelectedDocument.Number}.",
            "Document PDF",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
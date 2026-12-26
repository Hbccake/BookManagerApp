using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookManagerApp.ViewModel;

public partial class AddBookViewModel : ViewModelBase
{
    public DialogMode Mode { get; }
    public string ButtonActionText => Mode == DialogMode.Add ? "Add" : "Save";

    public ObservableCollection<Author> AvailableAuthors { get; } = new();
    public ObservableCollection<AuthorRowViewModel> AuthorRows { get; } = new();
    public ObservableCollection<Publisher> Publishers { get; } = new();
    public ObservableCollection<Genre> Genres { get; } = new();
    [ObservableProperty]
    public partial Genre? SelectedGenre { get; set; }
    [ObservableProperty]
    public partial Publisher? SelectedPublisher { get; set; }
    private readonly Action _onReturn;
    private readonly Book? _book;
    public Book FormBook { get; }
    public AddBookViewModel(IDialogService dialogService, Action onReturn, DialogMode mode, Book? book) : base(dialogService)
    {
        _onReturn = onReturn;
        Mode = mode;
        _book = book;
        FormBook = book is null ? new Book() : new Book
        {
            Isbn = book.Isbn,
            Title = book.Title,
            PublicationYear = book.PublicationYear,
            Language = book.Language,
            GenreId = book.GenreId,
            PublisherId = book.PublisherId,
            PurchasePrice = book.PurchasePrice,
            Price = book.Price,
        };
    }

    protected override async Task? LoadDataAsync()
    {
        using var db = new BookmanagerContext();
        var publishers = await db.Publishers
                .AsNoTracking()
                .OrderBy(publisher => publisher.PublisherName)
                .ToListAsync();
        Publishers.Clear();
        foreach (var publisher in publishers)
        {
            Publishers.Add(publisher);
        }
        SelectedPublisher = Publishers.FirstOrDefault();
        if (_book is not null)
            SelectedPublisher = Publishers.FirstOrDefault(p => p.Id == _book.PublisherId);

        var genres = await db.Genres
                .AsNoTracking()
                .OrderBy(genre => genre.GenreName)
                .ToListAsync();
        Genres.Clear();
        foreach (var genre in genres)
        {
            Genres.Add(genre);
        }
        SelectedGenre = Genres.FirstOrDefault();

        if (_book is not null)
            SelectedGenre = Genres.FirstOrDefault(g => g.Id == _book.GenreId);


        var authors = await db.Authors
                .AsNoTracking()
                .OrderBy(author => author.LastName)

                .ToListAsync();
        AvailableAuthors.Clear();
        foreach (var author in authors)
        {
            AvailableAuthors.Add(author);
        }


        AuthorRows.Clear();
        if (_book is not null)
        {
            var selectedAuthorIds = _book.Authors
                .Select(author => author.Id).ToArray();
            foreach (var author in AvailableAuthors
                .Where(author => selectedAuthorIds.Contains(author.Id)))

                AuthorRows.Add(new AuthorRowViewModel { SelectedAuthor = author });

        }
        if (AuthorRows.Count == 0) AddAuthorRow();





    }

    [RelayCommand]
    private void Return()
    {
        var result = MessageBox.Show("Discard unsaved changes and return to the book list?", "Discard Unsaved Changes", MessageBoxButton.OKCancel);

        if (result == MessageBoxResult.OK)
            _onReturn?.Invoke();
    }

    [RelayCommand]
    private void AddAuthorRow()
    {
        if (AuthorRows.Count <= 9)
            AuthorRows.Add(new AuthorRowViewModel());
        //AvailableAuthors.Remove()
    }
    [RelayCommand]
    private void RemoveAuthorRow()
    {
        if (AuthorRows.Count > 1)
            AuthorRows.RemoveAt(AuthorRows.Count - 1);
    }

    private void ProposedSalePrice(decimal purchasePrice)
    {
        Math.Round(purchasePrice * 1.30m * 1.06m, 2);
    }
}

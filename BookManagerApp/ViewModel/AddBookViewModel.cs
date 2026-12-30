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
    private readonly Action<ViewModelBase> _markOtherTabsInvalid;
    public ObservableCollection<Author> Authors { get; } = new();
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
    private readonly Func<Book, Task<bool>> _saveBook;
    public decimal SalePrice
    {
        get => field;
        set
        {
            if (SetProperty(ref field, value))
            {
                FormBook.Price = value;

            }
        }
    }
    public decimal PurchasePrice
    {
        get => field;
        set
        {
            if (SetProperty(ref field, value))
            {
                FormBook.PurchasePrice = value;
                SalePrice = ProposedSalePrice;
                OnPropertyChanged(nameof(ProposedSalePrice));
            }
        }
    }
    private decimal ProposedSalePrice => Math.Round(PurchasePrice * 1.30m * 1.06m, 2);

    public AddBookViewModel(IDialogService dialogService, Action onReturn, DialogMode mode, Book? book, Func<Book, Task<bool>> saveBook, Action<ViewModelBase> markOtherTabsInvalid) : base(dialogService)
    {
        _onReturn = onReturn;
        Mode = mode;
        _book = book;
        _saveBook = saveBook;
        _markOtherTabsInvalid = markOtherTabsInvalid;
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
        var savedPurchasePrice = FormBook.PurchasePrice;
        var savedSalePrice = FormBook.Price;
        PurchasePrice = savedPurchasePrice;
        SalePrice = savedSalePrice;
    }

    protected override async Task LoadDataAsync()
    {
        await using var db = new BookManagerContext();
        var publishers = await db.Publishers
                .AsNoTracking()
                .OrderBy(publisher => publisher.PublisherName)
                .ToListAsync();
        Publishers.Clear();
        foreach (var publisher in publishers)
        {
            Publishers.Add(publisher);
        }
        SelectedPublisher = _book is null ? null : Publishers.FirstOrDefault(p => p.Id == _book.PublisherId);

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
        SelectedGenre = _book is null ? null : Genres.FirstOrDefault(g => g.Id == _book.GenreId);

        if (_book is not null)
            SelectedGenre = Genres.FirstOrDefault(g => g.Id == _book.GenreId);


        var authors = await db.Authors
                .AsNoTracking()
                .OrderBy(author => author.LastName)
                .ToListAsync();
        Authors.Clear();
        foreach (var author in authors)
        {
            Authors.Add(author);
        }

        AuthorRows.Clear();
        if (_book is not null)
        {
            var selectedAuthorIds = _book.Authors
                .Select(author => author.Id).ToArray();
            foreach (var author in Authors
                .Where(author => selectedAuthorIds.Contains(author.Id)))

                AuthorRows.Add(new AuthorRowViewModel(UpdateAuthorList) { SelectedAuthor = author });

        }
        if (AuthorRows.Count == 0) AddAuthorRow();
        UpdateAuthorList();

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
            AuthorRows.Add(new AuthorRowViewModel(UpdateAuthorList));
        UpdateAuthorList();
    }
    [RelayCommand]
    private void RemoveAuthorRow()
    {
        if (AuthorRows.Count > 1)
            AuthorRows.RemoveAt(AuthorRows.Count - 1);
        UpdateAuthorList();
    }
    [RelayCommand]
    private void ResetProposedSalePrice()
    {
        SalePrice = ProposedSalePrice;
    }

    [RelayCommand]
    private void AddAuthor()
    {
        var dialogViewModel = new AuthorViewModel(_dialogService, _markOtherTabsInvalid);

        if (_dialogService.ShowDialog(
                DialogType.Author, DialogMode.Add, dialogViewModel) != true)
            return;

        var author = dialogViewModel.CreatedAuthor;
        if (author is null)
            return;

        if (!Authors.Any(a => a.Id == author.Id))
            Authors.Add(author);
        UpdateAuthorList();

        var row = AuthorRows.FirstOrDefault(r => r.SelectedAuthor is null);
        if (row is null && AuthorRows.Count < 10)
        {
            AddAuthorRow();
            row = AuthorRows.LastOrDefault();
        }

        if (row is not null)
            row.SelectedAuthor = author;
    }
    private void UpdateAuthorList()
    {
        var selectedAuthorIds = AuthorRows
            .Where(a => a.SelectedAuthor is not null)
            .Select(a => a.SelectedAuthor!.Id)
            .ToArray();

        foreach (var row in AuthorRows)
        {
            var currentSelectionId = row.SelectedAuthor?.Id;

            var authors = Authors.Where(a =>
            !selectedAuthorIds
            .Contains(a.Id) ||
            a.Id == currentSelectionId)
                .ToList();

            for (var index = 0; index < authors.Count; index++)
            {
                if (index < row.AvailableAuthors.Count && row.AvailableAuthors[index].Id == authors[index].Id)
                {
                    continue;
                }

                var existingIndex = -1;
                for (var searchIndex = index + 1;
                     searchIndex < row.AvailableAuthors.Count;
                     searchIndex++)
                {
                    if (row.AvailableAuthors[searchIndex].Id == authors[index].Id)
                    {
                        existingIndex = searchIndex;
                        break;
                    }
                }

                if (existingIndex >= 0)
                    row.AvailableAuthors.Move(existingIndex, index);
                else
                    row.AvailableAuthors.Insert(index, authors[index]);
            }

            while (row.AvailableAuthors.Count > authors.Count)
                row.AvailableAuthors.RemoveAt(row.AvailableAuthors.Count - 1);
        }
    }
    public async Task<bool> AddGenreAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var genre = new Genre { GenreName = name.Trim() };

        await using var db = new BookManagerContext();
        try
        {

            db.Genres.Add(genre);
            await db.SaveChangesAsync();
            Genres.Add(genre);
            SelectedGenre = genre;
            _markOtherTabsInvalid(this);
            return true;

        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            return false;
        }
    }

    public async Task<bool> AddPublisherAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var publisher = new Publisher { PublisherName = name.Trim() };

        await using var db = new BookManagerContext();
        try
        {
            db.Publishers.Add(publisher);
            await db.SaveChangesAsync();

            Publishers.Add(publisher);
            SelectedPublisher = publisher;
            _markOtherTabsInvalid(this);
            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            return false;
        }
    }
    [RelayCommand]
    private async Task SaveAsync()
    {

        if (FormBook.PublicationYear is not null &&
          FormBook.PublicationYear is < 1000 or > 9999)
        {
            MessageBox.Show("Publication year must be four digits.");
            return;
        }

        var missingField = new List<string>();
        if (string.IsNullOrWhiteSpace(FormBook.Isbn)) missingField.Add("ISBN");
        if (string.IsNullOrWhiteSpace(FormBook.Title)) missingField.Add("Title");
        if (!AuthorRows.Any(row => row.SelectedAuthor is not null)) missingField.Add("Author");
        if (SelectedGenre is null) missingField.Add("Genre");
        if (SelectedPublisher is null) missingField.Add("Publisher");
        if (PurchasePrice <= 0) missingField.Add("Purchase price");
        if (SalePrice <= 0) missingField.Add("Sale price");

        if (missingField.Count > 0)
        {
            MessageBox.Show($"Please fill in: {string.Join(", ", missingField)} before saving.");

            return;
        }
        try
        {
            FormBook.GenreId = SelectedGenre!.Id;
            FormBook.PublisherId = SelectedPublisher!.Id;
            FormBook.Price = SalePrice;
            FormBook.Authors = AuthorRows
                .Where(row => row.SelectedAuthor is not null)
                .Select(row => row.SelectedAuthor!)
                .ToList();
            if (await _saveBook(FormBook))
                _onReturn();

        }
        catch (Exception e)
        {
            MessageBox.Show($"Could not save book. {e.Message}");
        }
    }
}



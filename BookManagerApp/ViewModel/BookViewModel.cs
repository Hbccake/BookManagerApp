using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookManagerApp.ViewModel;

public partial class BookViewModel : ViewModelBase
{

    private readonly Action<ViewModelBase> _windowChange;
    private readonly Action<ViewModelBase> _markOtherTabsInvalid;

    public BookViewModel(IDialogService dialogService, Action<ViewModelBase> windowChange, Action<ViewModelBase> markOtherTabsInvalid) : base(dialogService)
    {
        _windowChange = windowChange;
        _markOtherTabsInvalid = markOtherTabsInvalid;
    }

    [RelayCommand]
    private async Task OpenAddBook() { await OpenBookFormAsync(DialogMode.Add); }
    [RelayCommand]
    private async Task OpenEditBook()
    {
        if (SelectedBook is null) return;

        await OpenBookFormAsync(DialogMode.Edit, SelectedBook);
    }
    public async Task OpenBookFormAsync(DialogMode mode, Book? book = null)
    {
        try
        {
            Func<Book, Task<bool>> formOptionBook =
                mode == DialogMode.Add
                ? AddBookAsync
                : form => EditBookAsync(book!.Isbn, form);

            Func<Book, Task<bool>> saveBook = async form =>
                 {
                     var saved = await formOptionBook(form);
                     if (saved)
                     {
                         await ReloadAsync();
                         if (mode == DialogMode.Edit)
                             SelectedBook = Books.FirstOrDefault(loadedBook => loadedBook.Isbn == form.Isbn);
                     }
                     _markOtherTabsInvalid(this);
                     return saved;
                 };

            var bookForm = new AddBookViewModel(
                _dialogService,
                () => _windowChange(this),
                mode,
                book,
                saveBook,
                _markOtherTabsInvalid);

            await bookForm.EnsureLoadedAsync();
            _windowChange(bookForm);
        }
        catch (Exception e)
        {
            MessageBox.Show($"{e.Message}");
        }
    }

    public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();
    [ObservableProperty]
    public partial Book? SelectedBook { get; set; }

    protected override async Task LoadDataAsync()
    {
        await using var db = new BookManagerContext();

        var books = await db.Books
             .AsNoTracking()
             .Include(book => book.Publisher)
             .Include(book => book.Genre)
             .Include(book => book.Authors)
             .OrderBy(book => book.Title)
             .ToListAsync();

        Books.Clear();
        foreach (var book in books)
            Books.Add(book);

    }

    public async Task<bool> AddBookAsync(Book formBook)
    {
        await using var db = new BookManagerContext();
        try
        {


            var cleanIsbn = formBook.Isbn.Replace("-", "").Replace(" ", "").Trim();

            if (await db.Books.AnyAsync(b => b.Isbn == cleanIsbn))
            {
                MessageBox.Show("A book with this ISBN already exists.", "Duplicate ISBN", MessageBoxButton.OK);
                return false;
            }
            if (cleanIsbn.Length < 10)
            {
                MessageBox.Show("ISBN too short, ISBN should be minimum 10 characters.", "ISBN error", MessageBoxButton.OK);
                return false;
            }

            var authorId = formBook.Authors.Select(author => author.Id).Distinct().ToList();
            var authors = await db.Authors.Where(author => authorId.Contains(author.Id)).ToListAsync();

            var newBook = new Book
            {
                Isbn = cleanIsbn,
                Title = formBook.Title,
                PublicationYear = formBook.PublicationYear,
                Language = formBook.Language,
                GenreId = formBook.GenreId,
                PublisherId = formBook.PublisherId,
                PurchasePrice = formBook.PurchasePrice,
                Price = formBook.Price,
                Authors = authors


            };

            db.Books.Add(newBook);
            await db.SaveChangesAsync();

            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show($"Book could not be loaded. {e.Message}");
            return false;
        }
    }

    public async Task<bool> EditBookAsync(string originalIsbn, Book formBook)
    {
        await using var db = new BookManagerContext();

        try
        {
            var bookToUpdate = await db.Books
                .Include(book => book.Authors)
                .FirstOrDefaultAsync(book => book.Isbn == originalIsbn);
            if (bookToUpdate is null) return false;


            var authorId = formBook.Authors.Select(author => author.Id).Distinct().ToList();
            var authors = await db.Authors
                .Where(author => authorId
                .Contains(author.Id))
                .ToListAsync();
            bookToUpdate.Isbn = formBook.Isbn;
            bookToUpdate.Title = formBook.Title;
            bookToUpdate.PublicationYear = formBook.PublicationYear;
            bookToUpdate.Language = formBook.Language;
            bookToUpdate.GenreId = formBook.GenreId;
            bookToUpdate.PublisherId = formBook.PublisherId;
            bookToUpdate.PurchasePrice = formBook.PurchasePrice;
            bookToUpdate.Price = formBook.Price;
            bookToUpdate.Authors = authors;
            await db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            return false;
        }
    }


    [RelayCommand]
    public async Task RemoveBookAsync()
    {
        var selectedBook = SelectedBook;
        if (selectedBook is null) return;
        var result = MessageBox.Show(
            $"Are you sure you want to delete {selectedBook.Title}?",
            "Delete Author",
            MessageBoxButton.YesNo);
        if (result != MessageBoxResult.Yes) return;

        await using var db = new BookManagerContext();
        try
        {

            var book = await db.Books.Include(b => b.Authors)
                .FirstOrDefaultAsync(b => b.Isbn == selectedBook.Isbn);
            if (book is null) return;

            book.Authors.Clear();
            db.Books.Remove(book);
            await db.SaveChangesAsync();
            Books.Remove(selectedBook);
            SelectedBook = null;
            _markOtherTabsInvalid(this);
        }
        catch (Exception e)
        {
            MessageBox.Show($"Could not remove book. {e.Message}");
        }
    }

}

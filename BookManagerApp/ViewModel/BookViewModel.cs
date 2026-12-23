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


    public BookViewModel(IDialogService dialogService, Action<ViewModelBase> windowChange) : base(dialogService)
    {
        _windowChange = windowChange;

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
        var bookForm = new AddBookViewModel(_dialogService, () => _windowChange(this), mode, book);
        await bookForm.EnsureLoadedAsync();
        _windowChange(bookForm);
    }

    public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();
    [ObservableProperty]
    public partial Book? SelectedBook { get; set; }


    //public Book? SelectedBook
    //{
    //    get { return field; }
    //    set
    //    {
    //        if (field == value) return;
    //        field = value;
    //        OnPropertyChanged();

    //    }
    //}
    protected override async Task LoadDataAsync()
    {
        using var db = new BookmanagerContext();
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
        //SelectedBook = books.FirstOrDefault();
    }




    public async Task<bool> AddBookAsync(Book formBook)
    {
        using var db = new BookmanagerContext();

        if (await db.Books.AnyAsync(book => book.Isbn == formBook.Isbn))
        {
            MessageBox.Show("The book ISBN already exists in the database.", "Duplicate ISBN", MessageBoxButton.OK);
            return false;
        }

        var authorId = formBook.Authors.Select(author => author.Id).Distinct().ToArray();
        var authors = await db.Authors.Where(author => authorId.Contains(author.Id)).ToListAsync();

        var newBook = new Book
        {
            Isbn = formBook.Isbn,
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

    public async Task<bool> EditBookAsync(string originalIsbn, Book formBook)
    {
        using var db = new BookmanagerContext();


        var bookToUpdate = await db.Books
            .Include(book => book.Authors)
            .FirstOrDefaultAsync(book => book.Isbn == originalIsbn);
        if (bookToUpdate is null) return false;


        var authorId = formBook.Authors.Select(author => author.Id).Distinct().ToArray();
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


    [RelayCommand]
    public async Task RemoveBookAsync()
    {

        var selectedBook = SelectedBook;
        if (selectedBook is null) return;
        using var db = new BookmanagerContext();

        var book = await db.Books.Include(b => b.Authors)
            .FirstOrDefaultAsync(b => b.Isbn == selectedBook.Isbn);
        if (book is null) return;


        book.Authors.Clear();
        db.Books.Remove(book);
        await db.SaveChangesAsync();
        Books.Remove(selectedBook);
        SelectedBook = null;

    }

}

using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace BookManagerApp.ViewModel;

public partial class BookViewModel : ViewModelBase
{

    private readonly Action<ViewModelBase> _windowChange;


    public BookViewModel(IDialogService dialogService, Action<ViewModelBase> windowChange) : base(dialogService)
    {
        _windowChange = windowChange;

    }

    [RelayCommand]
    private void OpenAddBook() => OpenBookForm(DialogMode.Add);
    [RelayCommand]
    private void OpenEditBook() => OpenBookForm(DialogMode.Edit);

    private void OpenBookForm(DialogMode mode)
    {
        var bookForm = new AddBookViewModel(_dialogService, () => _windowChange(this), mode);
        _windowChange(bookForm);
    }

    private Task? _loadTask;
    private bool _hasLoadedBooks;

    public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();
    public ObservableCollection<AuthorDisplay> Authors { get; } = new ObservableCollection<AuthorDisplay>();

    public Book? SelectedBook
    {
        get { return field; }
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();

        }
    }
    public override Task OnChangedToTabAsync() => EnsureLoadedAsync();


    public async Task EnsureLoadedAsync()
    {
        if (_hasLoadedBooks) return;
        try
        {
            await (_loadTask ??= LoadBooksAsync());
        }
        catch
        {
            _loadTask = null;
            throw;
        }
    }




    private async Task LoadBooksAsync()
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
        _hasLoadedBooks = true;

    }

    public async Task ReloadBooksAsync()
    {
        _hasLoadedBooks = false;
        _loadTask = null;
        await EnsureLoadedAsync();
    }



}

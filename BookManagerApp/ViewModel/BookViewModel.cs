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

    public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();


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
    }
}

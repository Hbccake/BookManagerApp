using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
namespace BookManagerApp.ViewModel;

public partial class AuthorViewModel : ViewModelBase
{
    private readonly Action<ViewModelBase> _markOtherTabsInvalid;
    private bool _isLoadingAuthors;
    [ObservableProperty]

    public partial ObservableCollection<Author> Authors { get; set; } = [];

    public ObservableCollection<TitlesByAuthor> Books { get; } = new ObservableCollection<TitlesByAuthor>();
    [ObservableProperty]
    private string firstName = string.Empty;
    [ObservableProperty]
    private string lastName = string.Empty;
    public Author? CreatedAuthor { get; private set; }
    public AuthorViewModel(IDialogService dialogService, Action<ViewModelBase> markOtherTabsInvalid) : base(dialogService)
    {
        _markOtherTabsInvalid = markOtherTabsInvalid;

    }

    public Author? SelectedAuthor
    {
        get { return field; }
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
            if (!_isLoadingAuthors)
                _ = LoadBooksAsync(value);
        }
    }


    private async Task LoadBooksAsync(Author author)
    {
        if (author is null)
        {
            Books.Clear();
            return;
        }

        List<TitlesByAuthor> books;
        try
        {
            await using var db = new BookManagerContext();

            books = await db.TitlesByAuthors
                .AsNoTracking()
                .Where(b => b.Id == author.Id)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        catch (Exception e)
        {
            MessageBox.Show($"Could not load books: {e.Message}");
            return;
        }
        Books.Clear();
        foreach (var book in books)
        {
            Books.Add(book);

        }

    }
    protected override async Task LoadDataAsync()
    {
        await using var db = new BookManagerContext();


        var authors = await db.Authors
             .AsNoTracking()
             .Include(a => a.Isbns)
             .OrderBy(a => a.LastName)
             .ThenBy(a => a.FirstName)
             .ToListAsync();

        var selectedAuthorId = SelectedAuthor?.Id;
        _isLoadingAuthors = true;

        try
        {
            Authors = new ObservableCollection<Author>(authors);
            if (selectedAuthorId is not null)
                SelectedAuthor = Authors.FirstOrDefault(author => author.Id == selectedAuthorId);
        }
        finally
        {
            _isLoadingAuthors = false;
        }
        if (SelectedAuthor is not null)
            await LoadBooksAsync(SelectedAuthor);



    }
    public async Task<bool> AddAuthorAsync()
    {
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
        {
            MessageBox.Show("Enter both a first and last name.");
            return false;
        }
        await using var db = new BookManagerContext();

        try
        {
            if (await db.Authors.AnyAsync(author => author.FirstName == FirstName && author.LastName == LastName))
            {
                MessageBox.Show("The author already exists in the database.", "Author exists", MessageBoxButton.OK);
                return false;
            }

            var newAuthor = new Author { FirstName = FirstName, LastName = LastName };


            db.Authors.Add(newAuthor);
            await db.SaveChangesAsync();
            Authors.Add(newAuthor);
            CreatedAuthor = newAuthor;
            _markOtherTabsInvalid(this);
            return true;
        }
        catch (Exception e)
        {
            MessageBox.Show($"Author could not be added.{e.Message}");
            return false;
        }
    }

    public async Task<bool> EditAuthorAsync()
    {
        if (SelectedAuthor is null) return false;
        await using var db = new BookManagerContext();

        try
        {
            var firstName = FirstName.Trim();
            var lastName = LastName.Trim();
            var authorExists = await db.Authors
                .AnyAsync(author =>
                    author.Id != SelectedAuthor.Id &&
                    author.FirstName == firstName &&
                    author.LastName == lastName);

            if (authorExists)
            {
                MessageBox.Show("The author already exists in the database.", "Author exists", MessageBoxButton.OK);
                return false;
            }

            if (SelectedAuthor.FirstName == firstName && SelectedAuthor.LastName == lastName)
                return true;

            var authorToUpdate = await db.Authors
                .Include(author => author.Isbns)
                .FirstOrDefaultAsync(author => author.Id == SelectedAuthor.Id);
            if (authorToUpdate is null) return false;

            authorToUpdate.FirstName = firstName;
            authorToUpdate.LastName = lastName;

            await db.SaveChangesAsync();
            var index = Authors.IndexOf(SelectedAuthor);
            if (index >= 0)
                Authors[index] = authorToUpdate;
            SelectedAuthor = authorToUpdate;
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
    private void OpenAddAuthorDialog()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        _dialogService.ShowDialog(DialogType.Author, DialogMode.Add, this);
    }

    [RelayCommand]
    private void OpenEditAuthorDialog()
    {
        if (SelectedAuthor is null) return;

        FirstName = SelectedAuthor.FirstName;
        LastName = SelectedAuthor.LastName;

        _dialogService.ShowDialog(DialogType.Author, DialogMode.Edit, this);
    }
    [RelayCommand]
    public async Task RemoveAuthorAsync()
    {
        var selectedAuthor = SelectedAuthor;
        if (selectedAuthor is null) return;

        var result = MessageBox.Show(
            $"Are you sure you want to delete {selectedAuthor.FirstName} {selectedAuthor.LastName}?",
            "Delete Author",
            MessageBoxButton.YesNo);
        if (result != MessageBoxResult.Yes) return;

        await using var db = new BookManagerContext();
        try
        {
            var author = await db.Authors.Include(a => a.Isbns)
                .FirstOrDefaultAsync(a => a.Id == selectedAuthor.Id);
            if (author is null) return;

            author.Isbns.Clear();
            db.Authors.Remove(author);
            await db.SaveChangesAsync();

            Authors.Remove(selectedAuthor);
            SelectedAuthor = null;
            _markOtherTabsInvalid(this);
        }
        catch (Exception e)
        {
            MessageBox.Show($"Author could not be removed.{e.Message}");
        }
    }


}

using BookManagerApp.Model;
using BookManagerApp.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
namespace BookManagerApp.ViewModel;

public partial class AuthorViewModel : ViewModelBase
{
    private Task? _loadTask;
    private bool _hasLoadedAuthors;

    public ObservableCollection<AuthorDisplay> Authors { get; set; } = new ObservableCollection<AuthorDisplay>();
    public ObservableCollection<TitlesByAuthor> Books { get; } = new ObservableCollection<TitlesByAuthor>();
    public AuthorViewModel(IDialogService dialogService) : base(dialogService)
    {

    }

    public AuthorDisplay? SelectedAuthor
    {
        get { return field; }
        set
        {
            if (field == value) return;
            field = value;
            OnPropertyChanged();
            _ = LoadBooksAsync(value);
        }
    }
    public override Task OnChangedToTabAsync() => EnsureLoadedAsync();


    public async Task EnsureLoadedAsync()
    {
        if (_hasLoadedAuthors) return;
        try
        {
            await (_loadTask ??= LoadAuthorsAsync());
        }
        catch
        {
            _loadTask = null;
            throw;
        }
    }


    private async Task LoadBooksAsync(AuthorDisplay author)
    {
        if (author is null)
        {
            Books.Clear();
            return;
        }
        using var db = new BookmanagerContext();
        var books = await db.TitlesByAuthors
            .AsNoTracking()
            .Where(b => b.Id == author.Id)
            .OrderBy(b => b.Title)

            .ToListAsync();

        Books.Clear();
        foreach (var book in books)
        {
            Books.Add(book);

        }
    }

    private async Task LoadAuthorsAsync()
    {
        using var db = new BookmanagerContext();
        var authors = await db.Authors
             .AsNoTracking()
             .Include(b => b.Isbns)
             .OrderBy(a => a.LastName)
             .ThenBy(a => a.FirstName)
             .Select(a => new AuthorDisplay()
             {
                 Id = a.Id,
                 DisplayName = a.LastName + ", " + a.FirstName,
                 NumberOfTitles = a.Isbns.Count
             })
             .ToListAsync();

        Authors.Clear();
        foreach (var author in authors)
            Authors.Add(author);


        _hasLoadedAuthors = true;
    }

    public async Task ReloadAuthorsAsync()
    {
        _hasLoadedAuthors = false;
        _loadTask = null;
        await EnsureLoadedAsync();
    }

}
public class AuthorDisplay
{
    public int Id { get; set; }

    public string DisplayName { get; set; } = null!;
    public int NumberOfTitles { get; set; }
}
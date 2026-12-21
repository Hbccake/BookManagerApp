using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
namespace BookManagerApp.ViewModel;

public partial class AuthorViewModel : ViewModelBase
{

    private bool _isLoadingAuthors;
    [ObservableProperty]

    public partial ObservableCollection<AuthorDisplay> Authors { get; set; } = [];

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
            if (!_isLoadingAuthors)
                _ = LoadBooksAsync(value);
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

    protected override async Task LoadDataAsync()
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
        var selectedAuthorId = SelectedAuthor?.Id;
        _isLoadingAuthors = true;

        try
        {
            Authors = new ObservableCollection<AuthorDisplay>(authors);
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



}
public class AuthorDisplay
{
    public int Id { get; set; }

    public string DisplayName { get; set; } = null!;
    public int NumberOfTitles { get; set; }
}
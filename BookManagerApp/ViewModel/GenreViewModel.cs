using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace BookManagerApp.ViewModel;

public partial class GenreViewModel : ViewModelBase
{

    public GenreViewModel(IDialogService dialogService) : base(dialogService)
    {

    }


    private bool _isLoadingGenres;

    public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();
    [ObservableProperty]
    public partial ObservableCollection<Genre> Genres { get; set; } = [];
    [ObservableProperty]
    public partial Genre? SelectedGenre { get; set; }

    [ObservableProperty]
    public partial string? BookLoadError { get; set; }
    partial void OnSelectedGenreChanged(Genre? value)
    {
        if (!_isLoadingGenres)
            _ = LoadBooksAsync(value);
    }

    public override Task OnChangedToTabAsync() => EnsureLoadedAsync();

    protected override async Task LoadDataAsync()
    {
        using var db = new BookmanagerContext();
        var genres = await db.Genres
             .AsNoTracking()
             .ToListAsync();
        _isLoadingGenres = true;
        try
        {
            Genres = new ObservableCollection<Genre>(genres);
            if (SelectedGenre is not null)
                SelectedGenre = Genres.FirstOrDefault(genre => genre.Id == SelectedGenre.Id);
        }
        finally
        {
            _isLoadingGenres = false;
        }
        if (SelectedGenre is not null)
            await LoadBooksAsync(SelectedGenre);

    }
    private async Task LoadBooksAsync(Genre? genre)
    {
        Books.Clear();
        BookLoadError = null;
        if (genre is null) return;

        try
        {
            using var db = new BookmanagerContext();
            var books = await db.Books
                .AsNoTracking().
                Where(book => book.GenreId == genre.Id)
                .Include(book => book.Authors)
                .OrderBy(book => book.Title)
                .ToListAsync();

            if (SelectedGenre?.Id != genre.Id) return;
            foreach (var book in books)
            {
                Books.Add(book);
            }
        }
        catch (Exception e)
        {
            if (SelectedGenre?.Id == genre.Id)
                BookLoadError = e.Message;
        }



    }


}

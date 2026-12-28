using BookManagerApp.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace BookManagerApp.ViewModel;

public partial class AuthorRowViewModel : ObservableObject
{
    private readonly Action? _onSelectedAuthorChanged;
    public ObservableCollection<Author> AvailableAuthors { get; } = new();

    [ObservableProperty]
    private Author? selectedAuthor;




    public AuthorRowViewModel(Action onSelectedAuthorChanged)
    {
        _onSelectedAuthorChanged = onSelectedAuthorChanged;
    }

    partial void OnSelectedAuthorChanged(Author? value)
    {
        _onSelectedAuthorChanged?.Invoke();
    }


}

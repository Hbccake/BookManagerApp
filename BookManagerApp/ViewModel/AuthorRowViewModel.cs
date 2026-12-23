using BookManagerApp.Model;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BookManagerApp.ViewModel;

public partial class AuthorRowViewModel : ObservableObject
{
    [ObservableProperty]
    private Author? selectedAuthor;
}

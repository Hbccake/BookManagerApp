using BookManagerApp.Services;
using CommunityToolkit.Mvvm.Input;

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
}

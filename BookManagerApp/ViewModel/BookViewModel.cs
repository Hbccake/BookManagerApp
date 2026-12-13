using BookManagerApp.Services;

namespace BookManagerApp.ViewModel;

public partial class BookViewModel : ViewModelBase
{
    public BookViewModel(IDialogService dialogService) : base(dialogService)
    {
    }

    public BookViewModel()
    {

    }
}

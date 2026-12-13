using BookManagerApp.Services;

namespace BookManagerApp.ViewModel;

public partial class GenreViewModel : ViewModelBase
{
    public GenreViewModel(IDialogService dialogService) : base(dialogService)
    {
    }

    public GenreViewModel()
    {

    }
}

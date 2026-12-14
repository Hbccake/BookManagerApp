using BookManagerApp.Services;

namespace BookManagerApp.ViewModel;

public partial class StartViewModel : ViewModelBase
{
    public StartViewModel(IDialogService dialogService) : base(dialogService)
    {
    }
}

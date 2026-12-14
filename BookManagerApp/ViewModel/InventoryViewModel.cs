using BookManagerApp.Services;

namespace BookManagerApp.ViewModel;

public partial class InventoryViewModel : ViewModelBase
{

    public InventoryViewModel(IDialogService dialogService) : base(dialogService)
    {
    }

}

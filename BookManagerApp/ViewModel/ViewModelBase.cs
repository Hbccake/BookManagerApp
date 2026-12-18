using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace BookManagerApp.ViewModel;

public partial class ViewModelBase : ObservableObject
{

    protected readonly IDialogService _dialogService;

    public ViewModelBase(IDialogService dialogService) => _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

    public virtual Task OnChangedToTabAsync() => Task.CompletedTask;

    [RelayCommand]
    private void OpenAddDialog(DialogType type)
    {

        _dialogService.ShowDialog(type, DialogMode.Add, this);
    }
    [RelayCommand]
    private async Task OpenEditDialog(DialogType type)
    {

        _dialogService.ShowDialog(type, DialogMode.Edit);
    }




}


using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace BookManagerApp.ViewModel;

public partial class ViewModelBase : ObservableObject
{

    private readonly IDialogService _dialogService;

    public ViewModelBase()
    {

    }


    public ViewModelBase(IDialogService dialogService) => _dialogService = dialogService;


    [RelayCommand]
    protected virtual void OpenDialog(DialogType type)
    {
        var result = _dialogService.ShowDialog(type);
        if (result == true)
        {

        }
    }
}


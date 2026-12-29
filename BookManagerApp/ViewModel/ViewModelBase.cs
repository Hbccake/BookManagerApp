using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace BookManagerApp.ViewModel;

public partial class ViewModelBase : ObservableObject
{

    protected readonly IDialogService _dialogService;

    public ViewModelBase(IDialogService dialogService) => _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

    private Task? _loadTask;
    private bool _hasLoaded;
    public virtual Task OnChangedToTabAsync() => EnsureLoadedAsync();
    public async Task EnsureLoadedAsync()
    {
        if (_hasLoaded) return;
        try
        {
            await (_loadTask ??= LoadDataAsync());
            _hasLoaded = true;
        }
        catch
        {
            _loadTask = null;
            throw;
        }
    }

    public async Task ReloadAsync()
    {
        _hasLoaded = false;
        _loadTask = null;
        await EnsureLoadedAsync();
    }

    public void InvalidateData()
    {
        _hasLoaded = false;
        _loadTask = null;
    }
    protected virtual Task? LoadDataAsync() => Task.CompletedTask;

    [RelayCommand]
    private void OpenAddDialog(DialogType type)
    {

        _dialogService.ShowDialog(type, DialogMode.Add, this);
    }
    [RelayCommand]
    private async Task OpenEditDialog(DialogType type)
    {

        _dialogService.ShowDialog(type, DialogMode.Edit, this);
    }




}


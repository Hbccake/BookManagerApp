using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
namespace BookManagerApp.ViewModel;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IDialogService _dialogService;
    private readonly Dictionary<int, ViewModelBase> _tabViewModels = new();

    [ObservableProperty]
    private ViewModelBase _currentViewModel;

    [ObservableProperty]
    private int _selectedTabIndex;
    [ObservableProperty]
    private string _navigationError;

    public MainWindowViewModel(IDialogService dialogService) : base(dialogService)
    {
        _dialogService = dialogService;
        CurrentViewModel = GetTabViewModel(0);
    }

    private ViewModelBase GetTabViewModel(int tabIndex)
    {
        if (_tabViewModels.TryGetValue(tabIndex, out var viewModel)) return viewModel;
        viewModel = tabIndex switch
        {
            0 => new StartViewModel(_dialogService),
            1 => new InventoryViewModel(_dialogService),
            2 => new AuthorViewModel(_dialogService, MarkOtherTabsInvalid),
            3 => new BookViewModel(_dialogService, vm => CurrentViewModel = vm, MarkOtherTabsInvalid),
            4 => new GenreViewModel(_dialogService),

            _ => CurrentViewModel
        };

        _tabViewModels[tabIndex] = viewModel;
        return viewModel;
    }

    partial void OnSelectedTabIndexChanged(int value)
    {
        _ = ChangeTabAsync(value);

    }
    private async Task ChangeTabAsync(int tabIndex)
    {
        NavigationError = null;
        try
        {
            var viewModel = GetTabViewModel(tabIndex);
            CurrentViewModel = viewModel;

            await viewModel.OnChangedToTabAsync();
        }
        catch (Exception e)
        {
            NavigationError = e.Message;
        }
    }

    private void MarkOtherTabsInvalid(ViewModelBase changedViewModel)
    {
        foreach (var viewModel in _tabViewModels.Values)
        {
            if (viewModel != changedViewModel)
                viewModel.InvalidateData();
        }

    }

}

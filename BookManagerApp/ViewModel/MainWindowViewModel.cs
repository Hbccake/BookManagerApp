using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
namespace BookManagerApp.ViewModel;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ViewModelBase _currentViewModel;
    [ObservableProperty]
    private int _selectedTabIndex;


    public MainWindowViewModel(IDialogService dialogService) : base(dialogService)
    {
        _dialogService = dialogService;
        CurrentViewModel = new StartViewModel(dialogService);
    }
    partial void OnSelectedTabIndexChanged(int value)
    {
        CurrentViewModel = value switch
        {
            0 => new StartViewModel(_dialogService),
            1 => new InventoryViewModel(_dialogService),
            2 => new AuthorViewModel(_dialogService),
            3 => new BookViewModel(_dialogService),
            4 => new GenreViewModel(_dialogService),
            5 => new AddBookViewModel(_dialogService),
            _ => CurrentViewModel
        };
    }


}

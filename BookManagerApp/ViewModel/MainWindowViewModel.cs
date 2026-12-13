using CommunityToolkit.Mvvm.ComponentModel;
namespace BookManagerApp.ViewModel;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentViewModel;
    [ObservableProperty]
    private int _selectedTabIndex;
    public MainWindowViewModel()
    {
        CurrentViewModel = new StartViewModel();
    }
    partial void OnSelectedTabIndexChanged(int value)
    {
        CurrentViewModel = value switch
        {
            0 => new StartViewModel(),
            1 => new InventoryViewModel(),
            2 => new AuthorViewModel(),
            3 => new BookViewModel(),
            4 => new GenreViewModel(),
            _ => CurrentViewModel
        };
    }


}

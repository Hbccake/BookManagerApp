using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookManagerApp.ViewModel;

public partial class AddBookViewModel : ViewModelBase
{
    public DialogMode Mode { get; }
    public string ButtonActionText => Mode == DialogMode.Add ? "Add" : "Save";

    [ObservableProperty]
    private Author? _selectedAuthor;

    public ObservableCollection<Author> AvailableAuthors { get; } = new();
    public ObservableCollection<Author> SelectedAuthors { get; } = new();
    private readonly Action _onReturn;

    public AddBookViewModel(IDialogService dialogService, Action onReturn, DialogMode mode) : base(dialogService)
    {
        _onReturn = onReturn;
        Mode = mode;
    }


    [RelayCommand]
    private void Return()
    {
        var result = MessageBox.Show("Discard unsaved changes and return to the book list?", "Discard Unsaved Changes", MessageBoxButton.OKCancel);

        if (result == MessageBoxResult.OK)
            _onReturn?.Invoke();
    }

    [RelayCommand]
    private void AddAuthorRow()
    {
        SelectedAuthors.Add(new Author());
    }
    [RelayCommand]
    private void RemoveAuthorRow(Author item)
    {
        if (SelectedAuthors.Count > 1)
        {
            SelectedAuthors.Remove(item);
        }
    }
}

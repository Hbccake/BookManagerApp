using BookManagerApp.Dialogs;
using System.Windows;

namespace BookManagerApp.Services;



public class DialogService : IDialogService
{


    public bool? ShowDialog(DialogType type, DialogMode mode, object? viewModel = null)
    {

        Window dialog = type switch
        {
            DialogType.Author => new AuthorFormDialog(mode),
            DialogType.Book => new BookFormDialog(mode),
            DialogType.Genre => new GenreDialog(mode),
            DialogType.Publisher => new PublisherDialog(mode),
            DialogType.Inventory => new InventoryDialog(),
            _ => throw new NotImplementedException()
        };

        dialog.DataContext = viewModel;
        dialog.Owner = Application.Current.MainWindow;
        dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        return dialog.ShowDialog();

    }


}


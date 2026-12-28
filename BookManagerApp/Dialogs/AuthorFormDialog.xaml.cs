using BookManagerApp.Services;
using BookManagerApp.ViewModel;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace BookManagerApp.Dialogs
{
    /// <summary>
    /// Interaction logic for AuthorFormDialog.xaml
    /// </summary>
    public partial class AuthorFormDialog : Window
    {
        private readonly DialogMode _mode;
        public AuthorFormDialog(DialogMode mode)
        {
            InitializeComponent();
            _mode = mode;
            ActionButton.Content = mode == DialogMode.Add ? "Add" : "Save";
            Loaded += (_, _) =>
            {

                firstNameBox.Focus();

            };
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not AuthorViewModel viewModel)
                return;

            var saved = _mode == DialogMode.Add
                ? await viewModel.AddAuthorAsync()
                : await viewModel.EditAuthorAsync();

            if (saved)
                DialogResult = true;
        }
    }
}

using BookManagerApp.Services;
using System.Windows;

namespace BookManagerApp.Dialogs
{
    /// <summary>
    /// Interaction logic for AuthorFormDialog.xaml
    /// </summary>
    public partial class AuthorFormDialog : Window
    {
        public AuthorFormDialog(DialogMode mode)
        {
            InitializeComponent();
            ActionButton.Content = mode == DialogMode.Add ? "Add" : "Save";
            Loaded += (_, _) =>
            {

                firstNameBox.Focus();

            };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}

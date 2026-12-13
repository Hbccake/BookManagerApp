using System.Windows;

namespace BookManagerApp.Dialogs
{
    /// <summary>
    /// Interaction logic for AuthorFormDialog.xaml
    /// </summary>
    public partial class AuthorFormDialog : Window
    {
        public AuthorFormDialog()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {

                firstNameBox.Focus();
                //textBox.SelectAll();
            };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}

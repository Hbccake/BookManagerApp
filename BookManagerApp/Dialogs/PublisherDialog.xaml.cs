using System.Windows;

namespace BookManagerApp.Dialogs
{
    /// <summary>
    /// Interaction logic for PublisherDialog.xaml
    /// </summary>
    public partial class PublisherDialog : Window
    {
        public PublisherDialog()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {

                NameBox.Focus();

            };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}

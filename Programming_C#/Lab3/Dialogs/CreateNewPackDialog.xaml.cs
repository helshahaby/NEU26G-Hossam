using System.Windows;
namespace QuizConfigurator.Dialogs;
public partial class CreateNewPackDialog : Window
{
    public string PackName => NameTextBox.Text;
    public CreateNewPackDialog() => InitializeComponent();
    private void Create_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PackName))
        {
            MessageBox.Show("Please enter a pack name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        DialogResult = true;
    }
}

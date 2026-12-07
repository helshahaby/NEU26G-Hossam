using System.Windows;
using QuizConfigurator.Models;

namespace QuizConfigurator.Dialogs;
public partial class PackOptionsDialog : Window
{
    public string PackName => NameTextBox.Text;
    public Difficulty SelectedDifficulty => (Difficulty)Math.Max(0, DifficultyCombo.SelectedIndex + 1);
    public int TimeLimit => int.TryParse(TimeTextBox.Text, out var value) ? value : 30;

    public PackOptionsDialog(QuestionPack pack)
    {
        InitializeComponent();
        NameTextBox.Text = pack.Name;
        DifficultyCombo.SelectedIndex = pack.Difficulty == Difficulty.Hard ? 2 : pack.Difficulty == Difficulty.Easy ? 0 : 1;
        TimeTextBox.Text = pack.TimeLimitInSeconds.ToString();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PackName) || !int.TryParse(TimeTextBox.Text, out var seconds) || seconds < 5 || seconds > 600)
        {
            MessageBox.Show("Enter a pack name and a time limit between 5 and 600 seconds.", "Validation",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
    }
}

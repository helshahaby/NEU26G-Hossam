using System.Windows;
using QuizConfigurator.ViewModels;

namespace QuizConfigurator.Dialogs;
public partial class ImportQuestionsDialog : Window
{
    private readonly ImportDialogViewModel viewModel;
    public ImportQuestionsDialog(ImportDialogViewModel vm)
    {
        InitializeComponent();
        viewModel = vm;
        DataContext = vm;
        Loaded += async (_, _) => await viewModel.LoadCategoriesAsync();
    }

    private async void Import_Click(object sender, RoutedEventArgs e)
    {
        // The bound command starts the asynchronous request. Wait for it before closing.
        await Task.Delay(50);
        while (viewModel.IsBusy) await Task.Delay(100);
        if (viewModel.ImportedQuestions.Count > 0) DialogResult = true;
    }
}

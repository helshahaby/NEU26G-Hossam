using System.Collections.ObjectModel;
using QuizConfigurator.Models;
using QuizConfigurator.Services;

namespace QuizConfigurator.ViewModels;

public class ImportDialogViewModel : ViewModelBase
{
    private readonly OpenTriviaService service;
    private TriviaCategory? selectedCategory;
    private Difficulty selectedDifficulty = Difficulty.Any;
    private int amount = 10;
    private string statusMessage = "Loading categories...";
    private bool isBusy;
    private List<Question> importedQuestions = new();

    public ImportDialogViewModel(OpenTriviaService service)
    {
        this.service = service;
        Categories = new ObservableCollection<TriviaCategory>();
        Difficulties = Enum.GetValues<Difficulty>();
        LoadCategoriesCommand = new AsyncRelayCommand(LoadCategoriesAsync);
        ImportCommand = new AsyncRelayCommand(ImportAsync, () => !IsBusy && Amount is >= 1 and <= 50);
    }

    public ObservableCollection<TriviaCategory> Categories { get; }
    public Array Difficulties { get; }
    public TriviaCategory? SelectedCategory { get => selectedCategory; set { selectedCategory = value; OnPropertyChanged(); } }
    public Difficulty SelectedDifficulty { get => selectedDifficulty; set { selectedDifficulty = value; OnPropertyChanged(); } }
    public int Amount { get => amount; set { amount = value; OnPropertyChanged(); } }
    public string StatusMessage { get => statusMessage; set { statusMessage = value; OnPropertyChanged(); } }
    public bool IsBusy { get => isBusy; set { isBusy = value; OnPropertyChanged(); } }
    public List<Question> ImportedQuestions { get => importedQuestions; private set { importedQuestions = value; OnPropertyChanged(); } }
    public AsyncRelayCommand LoadCategoriesCommand { get; }
    public AsyncRelayCommand ImportCommand { get; }

    public async Task LoadCategoriesAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading categories...";
            var categories = await service.GetCategoriesAsync();
            Categories.Clear();
            foreach (var category in categories) Categories.Add(category);
            StatusMessage = $"Loaded {Categories.Count} categories.";
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
        finally { IsBusy = false; }
    }

    private async Task ImportAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Importing questions...";
            ImportedQuestions = await service.GetQuestionsAsync(Amount, SelectedCategory?.Id, SelectedDifficulty);
            StatusMessage = $"Successfully imported {ImportedQuestions.Count} questions.";
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
        finally { IsBusy = false; }
    }
}

namespace QuizConfigurator.ViewModels;

public class AnswerViewModel : ViewModelBase
{
    public AnswerViewModel(string text, bool isCorrect)
    {
        Text = text;
        IsCorrect = isCorrect;
    }
    public string Text { get; }
    public bool IsCorrect { get; }
    private bool isSelected;
    public bool IsSelected { get => isSelected; set { isSelected = value; OnPropertyChanged(); } }
    private bool showFeedback;
    public bool ShowFeedback { get => showFeedback; set { showFeedback = value; OnPropertyChanged(); } }
}

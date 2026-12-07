using QuizConfigurator.Models;

namespace QuizConfigurator.ViewModels;

public class QuestionViewModel : ViewModelBase
{
    private string text = "";
    private string answer1 = "";
    private string answer2 = "";
    private string answer3 = "";
    private string answer4 = "";
    private int correctAnswerIndex;

    public QuestionViewModel() { }
    public QuestionViewModel(Question question)
    {
        Text = question.Text;
        var a = question.Answers ?? new List<string>();
        Answer1 = a.ElementAtOrDefault(0) ?? "";
        Answer2 = a.ElementAtOrDefault(1) ?? "";
        Answer3 = a.ElementAtOrDefault(2) ?? "";
        Answer4 = a.ElementAtOrDefault(3) ?? "";
        CorrectAnswerIndex = Math.Clamp(question.CorrectAnswerIndex, 0, 3);
    }

    public string Text { get => text; set { text = value; OnPropertyChanged(); } }
    public string Answer1 { get => answer1; set { answer1 = value; OnPropertyChanged(); } }
    public string Answer2 { get => answer2; set { answer2 = value; OnPropertyChanged(); } }
    public string Answer3 { get => answer3; set { answer3 = value; OnPropertyChanged(); } }
    public string Answer4 { get => answer4; set { answer4 = value; OnPropertyChanged(); } }
    public int CorrectAnswerIndex { get => correctAnswerIndex; set { correctAnswerIndex = value; OnPropertyChanged(); } }

    public Question ToModel() => new()
    {
        Text = Text,
        Answers = new List<string> { Answer1, Answer2, Answer3, Answer4 },
        CorrectAnswerIndex = CorrectAnswerIndex
    };

    public bool IsValid => !string.IsNullOrWhiteSpace(Text)
        && new[] { Answer1, Answer2, Answer3, Answer4 }.All(a => !string.IsNullOrWhiteSpace(a));
}

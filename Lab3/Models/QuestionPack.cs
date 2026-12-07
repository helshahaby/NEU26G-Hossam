namespace QuizConfigurator.Models;

public class QuestionPack
{
    public string Name { get; set; } = "New Question Pack";
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public int TimeLimitInSeconds { get; set; } = 30;
    public List<Question> Questions { get; set; } = new();
}

namespace QuizConfigurator.Models;

public class Question
{
    public string Text { get; set; } = "";
    public List<string> Answers { get; set; } = new() { "", "", "", "" };
    public int CorrectAnswerIndex { get; set; }
}

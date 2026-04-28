namespace ClavierDor.Models;

public enum Difficulty { Easy, Medium, Hard, Boss }

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public char CorrectAnswer { get; set; }
    public string Hint { get; set; } = string.Empty;
    public Difficulty Difficulty { get; set; }
    public string Category { get; set; } = string.Empty;
}
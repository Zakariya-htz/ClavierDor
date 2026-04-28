namespace ClavierDor.Models;

public class Score
{
    public int Id { get; set; }
    public int GameSessionId { get; set; }
    public GameSession? GameSession { get; set; }
    public int QuestionId { get; set; }
    public Question? Question { get; set; }
    public bool IsCorrect { get; set; }
    public int PointsEarned { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
}
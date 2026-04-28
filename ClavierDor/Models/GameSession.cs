namespace ClavierDor.Models;

public enum GameStage { Normal, Boss, GoldenKeyboard }
public enum GameStatus { InProgress, Completed, Abandoned }

public class GameSession
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player? Player { get; set; }
    public int Score { get; set; } = 0;
    public int CurrentQuestionIndex { get; set; } = 0;
    public int Level { get; set; } = 1;
    public GameStage Stage { get; set; } = GameStage.Normal;
    public GameStatus Status { get; set; } = GameStatus.InProgress;
    public bool JokerAvailable { get; set; } = true;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }
    public ICollection<Score> Scores { get; set; } = new List<Score>();
}
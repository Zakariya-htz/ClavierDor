using ClavierDor.Models;

namespace ClavierDor.DTOs;

public class AnswerDto
{
    public int SessionId { get; set; }
    public int QuestionId { get; set; }
    public char SelectedAnswer { get; set; }
}

public class AnswerResultDto
{
    public bool IsCorrect { get; set; }
    public int PointsEarned { get; set; }
    public char CorrectAnswer { get; set; }
    public string Message { get; set; } = string.Empty;
    public GameStateDto UpdatedState { get; set; } = new();
}

public class StartGameDto
{
    public int PlayerId { get; set; }
}

public class LeaderboardEntry
{
    public string PlayerName { get; set; } = string.Empty;
    public int BestScore { get; set; }
    public int GamesPlayed { get; set; }
}
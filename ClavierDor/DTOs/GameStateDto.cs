using ClavierDor.Models;

namespace ClavierDor.DTOs;

public class GameStateDto
{
    public int SessionId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public RoleType PlayerRole { get; set; }
    public int Score { get; set; }
    public int Level { get; set; }
    public GameStage Stage { get; set; }
    public GameStatus Status { get; set; }
    public bool JokerAvailable { get; set; }
    public QuestionDto? CurrentQuestion { get; set; }
}

public class QuestionDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string Hint { get; set; } = string.Empty;
    public Difficulty Difficulty { get; set; }
}
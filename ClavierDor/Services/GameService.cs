using ClavierDor.Data;
using ClavierDor.DTOs;
using ClavierDor.Models;
using Microsoft.EntityFrameworkCore;

namespace ClavierDor.Services;

public class GameService
{
    private readonly AppDbContext _db;

    public GameService(AppDbContext db) => _db = db;

    public async Task<Player> CreatePlayerAsync(string name, RoleType role)
    {
        var player = new Player { Name = name, Role = role, CreatedAt = DateTime.UtcNow };
        _db.Players.Add(player);
        await _db.SaveChangesAsync();
        return player;
    }

    public async Task<GameStateDto> StartGameAsync(int playerId)
    {
        var player = await _db.Players.FindAsync(playerId)
            ?? throw new Exception("Joueur introuvable");

        var session = new GameSession
        {
            PlayerId = playerId,
            Status = GameStatus.InProgress,
            Stage = GameStage.Normal,
            Level = 1,
            Score = 0,
            JokerAvailable = true,
            StartedAt = DateTime.UtcNow
        };

        _db.GameSessions.Add(session);
        await _db.SaveChangesAsync();

        return await BuildGameStateAsync(session, player);
    }

    public async Task<AnswerResultDto> AnswerAsync(AnswerDto dto)
    {
        var session = await _db.GameSessions
            .Include(s => s.Player)
            .FirstOrDefaultAsync(s => s.Id == dto.SessionId)
            ?? throw new Exception("Session introuvable");

        var question = await _db.Questions.FindAsync(dto.QuestionId)
            ?? throw new Exception("Question introuvable");

        bool isCorrect = dto.SelectedAnswer == question.CorrectAnswer;
        int points = isCorrect ? GetPoints(question.Difficulty) : 0;

        // Joker Back Developer : rattrapage automatique
        if (!isCorrect && session.Player!.Role == RoleType.BackDeveloper && session.JokerAvailable)
        {
            session.JokerAvailable = false;
            isCorrect = true;
            points = GetPoints(question.Difficulty) / 2;
        }

        if (isCorrect)
        {
            session.Score += points;
            session.Level++;
            session.CurrentQuestionIndex++;
            UpdateStage(session);
        }
        else
        {
            session.Status = GameStatus.Completed;
            session.EndedAt = DateTime.UtcNow;
        }

        _db.Scores.Add(new Score
        {
            GameSessionId = session.Id,
            QuestionId = dto.QuestionId,
            IsCorrect = isCorrect,
            PointsEarned = points,
            AnsweredAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        string msg = isCorrect
            ? (session.Status == GameStatus.Completed ? "Vous avez gagne le Clavier d'Or !" : "Bonne reponse !")
            : "Mauvaise reponse. Partie terminee.";

        return new AnswerResultDto
        {
            IsCorrect = isCorrect,
            PointsEarned = points,
            CorrectAnswer = question.CorrectAnswer,
            Message = msg,
            UpdatedState = await BuildGameStateAsync(session, session.Player!)
        };
    }

    public async Task<GameStateDto> ChangeQuestionAsync(int sessionId)
    {
        var session = await _db.GameSessions
            .Include(s => s.Player)
            .FirstOrDefaultAsync(s => s.Id == sessionId)
            ?? throw new Exception("Session introuvable");

        if (!session.JokerAvailable || session.Player!.Role != RoleType.FrontDeveloper)
            throw new Exception("Joker non disponible");

        session.JokerAvailable = false;
        session.CurrentQuestionIndex++;
        await _db.SaveChangesAsync();

        return await BuildGameStateAsync(session, session.Player!);
    }

    public async Task<string> GetHintAsync(int sessionId)
    {
        var session = await _db.GameSessions
            .Include(s => s.Player)
            .FirstOrDefaultAsync(s => s.Id == sessionId)
            ?? throw new Exception("Session introuvable");

        if (!session.JokerAvailable || session.Player!.Role != RoleType.MobileDeveloper)
            throw new Exception("Joker non disponible");

        var question = await GetCurrentQuestionAsync(session)
            ?? throw new Exception("Aucune question disponible");

        session.JokerAvailable = false;
        await _db.SaveChangesAsync();

        return question.Hint;
    }

    public async Task<GameStateDto?> ResumeGameAsync(int playerId)
    {
        var session = await _db.GameSessions
            .Include(s => s.Player)
            .Where(s => s.PlayerId == playerId && s.Status == GameStatus.InProgress)
            .OrderByDescending(s => s.StartedAt)
            .FirstOrDefaultAsync();

        if (session == null) return null;
        return await BuildGameStateAsync(session, session.Player!);
    }

    public async Task<List<GameSession>> GetHistoryAsync(int playerId)
        => await _db.GameSessions
            .Where(s => s.PlayerId == playerId)
            .OrderByDescending(s => s.StartedAt)
            .ToListAsync();

    public string GetPdfUrl(int sessionId) => $"/api/pdf/{sessionId}";

    public async Task<GameStateDto?> GetStateAsync(int sessionId)
    {
        var session = await _db.GameSessions
            .Include(s => s.Player)
            .FirstOrDefaultAsync(s => s.Id == sessionId);
        if (session == null) return null;
        return await BuildGameStateAsync(session, session.Player!);
    }

    public async Task<List<LeaderboardEntry>> GetLeaderboardAsync()
        => await _db.GameSessions
            .Include(s => s.Player)
            .Where(s => s.Status == GameStatus.Completed)
            .GroupBy(s => s.Player!.Name)
            .Select(g => new LeaderboardEntry
            {
                PlayerName = g.Key,
                BestScore = g.Max(s => s.Score),
                GamesPlayed = g.Count()
            })
            .OrderByDescending(e => e.BestScore)
            .Take(10)
            .ToListAsync();

    public async Task<GameSession?> GetSessionWithDetailsAsync(int sessionId)
        => await _db.GameSessions
            .Include(s => s.Player)
            .Include(s => s.Scores).ThenInclude(sc => sc.Question)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

    // ── Méthodes privées ──────────────────────────────────────────────

    private async Task<GameStateDto> BuildGameStateAsync(GameSession session, Player player)
    {
        var question = await GetCurrentQuestionAsync(session);

        return new GameStateDto
        {
            SessionId = session.Id,
            PlayerName = player.Name,
            PlayerRole = player.Role,
            Score = session.Score,
            Level = session.Level,
            Stage = session.Stage,
            Status = session.Status,
            JokerAvailable = session.JokerAvailable,
            CurrentQuestion = question == null ? null : new QuestionDto
            {
                Id = question.Id,
                Text = question.Text,
                OptionA = question.OptionA,
                OptionB = question.OptionB,
                OptionC = question.OptionC,
                OptionD = question.OptionD,
                Hint = question.Hint,
                Difficulty = question.Difficulty
            }
        };
    }

    private async Task<Question?> GetCurrentQuestionAsync(GameSession session)
{
    var difficulty = session.Stage switch
    {
        GameStage.Boss => Difficulty.Boss,
        GameStage.GoldenKeyboard => Difficulty.Hard,
        _ => session.Level <= 3 ? Difficulty.Easy : Difficulty.Medium
    };

    // Catégorie selon le rôle du joueur
    var category = session.Player!.Role switch
    {
        RoleType.FrontDeveloper => "Front",
        RoleType.BackDeveloper => "Back",
        RoleType.MobileDeveloper => "Mobile",
        _ => "Front"
    };

    var usedIds = await _db.Scores
        .Where(s => s.GameSessionId == session.Id)
        .Select(s => s.QuestionId)
        .ToListAsync();

    var questions = await _db.Questions
        .Where(q => q.Difficulty == difficulty
                 && q.Category == category
                 && !usedIds.Contains(q.Id))
        .ToListAsync();

    return questions.OrderBy(_ => Guid.NewGuid()).FirstOrDefault();
}


    private static int GetPoints(Difficulty d) => d switch
    {
        Difficulty.Easy => 100,
        Difficulty.Medium => 200,
        Difficulty.Hard => 400,
        Difficulty.Boss => 500,
        _ => 0
    };

    private static void UpdateStage(GameSession session)
    {
        if (session.Level >= 10)
        {
            session.Stage = GameStage.GoldenKeyboard;
            session.Status = GameStatus.Completed;
            session.EndedAt = DateTime.UtcNow;
        }
        else if (session.Level >= 7)
            session.Stage = GameStage.Boss;
        else
            session.Stage = GameStage.Normal;
    }
}
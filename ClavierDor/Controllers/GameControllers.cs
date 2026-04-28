using ClavierDor.DTOs;
using ClavierDor.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClavierDor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _game;

    public GameController(GameService game) => _game = game;

    [HttpPost("start")]
    public async Task<ActionResult<GameStateDto>> Start([FromBody] StartGameDto dto)
    {
        try { return Ok(await _game.StartGameAsync(dto.PlayerId)); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("answer")]
    public async Task<ActionResult<AnswerResultDto>> Answer([FromBody] AnswerDto dto)
    {
        try { return Ok(await _game.AnswerAsync(dto)); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("{sessionId}/joker/change-question")]
    public async Task<ActionResult<GameStateDto>> ChangeQuestion(int sessionId)
    {
        try { return Ok(await _game.ChangeQuestionAsync(sessionId)); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("{sessionId}/joker/hint")]
    public async Task<ActionResult<string>> GetHint(int sessionId)
    {
        try { return Ok(await _game.GetHintAsync(sessionId)); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("resume/{playerId}")]
    public async Task<ActionResult<GameStateDto?>> Resume(int playerId)
        => Ok(await _game.ResumeGameAsync(playerId));

    [HttpGet("history/{playerId}")]
    public async Task<ActionResult> History(int playerId)
        => Ok(await _game.GetHistoryAsync(playerId));
}
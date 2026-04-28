using ClavierDor.DTOs;
using ClavierDor.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClavierDor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScoreController : ControllerBase
{
    private readonly GameService _game;
    private readonly PdfExportService _pdf;

    public ScoreController(GameService game, PdfExportService pdf)
    {
        _game = game;
        _pdf = pdf;
    }

    [HttpGet("leaderboard")]
    public async Task<ActionResult<List<LeaderboardEntry>>> Leaderboard()
        => Ok(await _game.GetLeaderboardAsync());

    [HttpGet("export/{sessionId}")]
    public async Task<IActionResult> ExportPdf(int sessionId)
    {
        var session = await _game.GetSessionWithDetailsAsync(sessionId);
        if (session == null) return NotFound();

        var bytes = _pdf.GenerateScorePdf(session);
        return File(bytes, "application/pdf", $"score_{session.Player?.Name}_{sessionId}.pdf");
    }
}
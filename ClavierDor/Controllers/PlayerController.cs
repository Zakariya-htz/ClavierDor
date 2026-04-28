using ClavierDor.DTOs;
using ClavierDor.Models;
using ClavierDor.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClavierDor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayerController : ControllerBase
{
    private readonly GameService _game;

    public PlayerController(GameService game) => _game = game;

    [HttpPost]
    public async Task<ActionResult<Player>> Create([FromBody] CreatePlayerDto dto)
    {
        var player = await _game.CreatePlayerAsync(dto.Name, dto.Role);
        return Ok(player);
    }
}

public class CreatePlayerDto
{
    public string Name { get; set; } = string.Empty;
    public RoleType Role { get; set; }
}
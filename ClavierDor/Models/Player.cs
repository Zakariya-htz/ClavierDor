namespace ClavierDor.Models;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public RoleType Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<GameSession> Sessions { get; set; } = new List<GameSession>();
}
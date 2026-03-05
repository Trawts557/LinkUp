namespace LinkUp.Domain.Entities.Battleship;

public class BattleshipGame
{
    public int Id { get; set; }

    public string Player1Id { get; set; } = string.Empty;
    public string Player2Id { get; set; } = string.Empty;

    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAtUtc { get; set; }

    public GameStatus Status { get; set; } = GameStatus.Active;
    public GamePhase Phase { get; set; } = GamePhase.Placement;

    public string? CurrentTurnUserId { get; set; }
    public DateTime LastMoveAtUtc { get; set; } = DateTime.UtcNow;

    public string? WinnerUserId { get; set; }

    public bool Player1Ready { get; set; }
    public bool Player2Ready { get; set; }

    public List<BattleshipShip> Ships { get; set; } = new();
    public List<BattleshipAttack> Attacks { get; set; } = new();
}
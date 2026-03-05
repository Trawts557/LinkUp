namespace LinkUp.Domain.Entities.Battleship;

public class BattleshipAttack
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public BattleshipGame Game { get; set; } = default!;

    public string AttackerUserId { get; set; } = string.Empty;
    public string DefenderUserId { get; set; } = string.Empty;

    public int CellIndex { get; set; } 
    public AttackResult Result { get; set; }

    public DateTime AttackedAtUtc { get; set; } = DateTime.UtcNow;
}
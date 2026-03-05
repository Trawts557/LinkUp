namespace LinkUp.Domain.Entities.Battleship;

public class BattleshipShip
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public BattleshipGame Game { get; set; } = default!;

    public string OwnerUserId { get; set; } = string.Empty;

    public int Length { get; set; } 
    public string CellsCsv { get; set; } = string.Empty; 
    public bool IsSunk { get; set; }
}
namespace LinkUp.Application.DTOs.Battleship;

public class BattleshipGameRowDto
{
    public int GameId { get; set; }
    public string OpponentUserName { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public double HoursElapsed { get; set; }
}
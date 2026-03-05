namespace LinkUp.Application.DTOs.Battleship;
public class BattleshipHistoryRowDto
{
    public int GameId { get; set; }
    public string OpponentUserName { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime FinishedAtUtc { get; set; }
    public double TotalHours { get; set; }
    public bool IWon { get; set; }
    public string WinnerLabel { get; set; } = string.Empty;
}
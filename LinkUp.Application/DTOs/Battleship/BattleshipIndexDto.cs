namespace LinkUp.Application.DTOs.Battleship;

public class BattleshipIndexDto
{
    public List<BattleshipGameRowDto> ActiveGames { get; set; } = new();
    public List<BattleshipHistoryRowDto> HistoryGames { get; set; } = new();

    public int TotalPlayed { get; set; }
    public int Won { get; set; }
    public int Lost { get; set; }
}
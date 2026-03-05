namespace LinkUp.Web.ViewModels.Battleship;

public class BattleshipIndexVm
{
    public List<BattleshipGameRowVm> ActiveGames { get; set; } = new();
    public List<BattleshipHistoryRowVm> HistoryGames { get; set; } = new();

    public int TotalPlayed { get; set; }
    public int Won { get; set; }
    public int Lost { get; set; }
}

public class BattleshipGameRowVm
{
    public int GameId { get; set; }
    public string OpponentUserName { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public double HoursElapsed { get; set; }
}

public class BattleshipHistoryRowVm
{
    public int GameId { get; set; }
    public string OpponentUserName { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime FinishedAtUtc { get; set; }
    public double TotalHours { get; set; }
    public bool IWon { get; set; }
    public string WinnerLabel { get; set; } = string.Empty;
}
namespace LinkUp.Application.DTOs.Battleship;

public class AttackStateDto
{
    public int GameId { get; set; }
    public bool IsMyTurn { get; set; }
    public string TurnMessage { get; set; } = string.Empty;

    public List<int> MyAttackedCells { get; set; } = new(); 
    public List<int> MyHits { get; set; } = new();          

    public bool GameFinished { get; set; }
    public string? WinnerUserId { get; set; }
}

public class AttackRequestDto
{
    public int GameId { get; set; }
    public int CellIndex { get; set; } 
    public string UserId { get; set; } = string.Empty;
}

public class MyBoardDto
{
    public int GameId { get; set; }
    public List<int> MyShipCells { get; set; } = new();
    public List<int> EnemyHitsOnMe { get; set; } = new(); 
}
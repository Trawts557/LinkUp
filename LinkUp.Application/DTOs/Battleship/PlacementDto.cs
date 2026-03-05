namespace LinkUp.Application.DTOs.Battleship;

public class PlacementStateDto
{
    public int GameId { get; set; }
    public bool IAmReady { get; set; }
    public bool OpponentReady { get; set; }
    public string StatusMessage { get; set; } = string.Empty;

    public List<int> RemainingShipLengths { get; set; } = new(); 
    public List<int> MyShipCells { get; set; } = new(); 
}

public class PlaceShipRequestDto
{
    public int GameId { get; set; }
    public int ShipLength { get; set; }
    public int StartCellIndex { get; set; } 
    public string Direction { get; set; } = "Right"; 
    public string UserId { get; set; } = string.Empty;
}
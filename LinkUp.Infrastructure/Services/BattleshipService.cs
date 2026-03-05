using LinkUp.Application.DTOs.Battleship;
using LinkUp.Application.Interfaces;
using LinkUp.Domain.Entities.Battleship;
using LinkUp.Infrastructure.Identity;
using LinkUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace LinkUp.Infrastructure.Services;

public class BattleshipService : IBattleshipService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BattleshipService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<BattleshipIndexDto> GetIndexAsync(string userId)
    {
        await Apply48HourRuleAsync(userId);

        var games = await _context.BattleshipGames
            .Where(g => (g.Player1Id == userId || g.Player2Id == userId))
            .ToListAsync();

        var active = games.Where(g => g.Status == GameStatus.Active).ToList();
        var history = games.Where(g => g.Status == GameStatus.Finished).ToList();

        var dto = new BattleshipIndexDto();

        foreach (var g in active)
        {
            string oppId = (g.Player1Id == userId) ? g.Player2Id : g.Player1Id;
            var opp = await _userManager.FindByIdAsync(oppId);

            dto.ActiveGames.Add(new BattleshipGameRowDto
            {
                GameId = g.Id,
                OpponentUserName = opp?.UserName ?? "Desconocido",
                StartedAtUtc = g.StartedAtUtc,
                HoursElapsed = (DateTime.UtcNow - g.StartedAtUtc).TotalHours
            });
        }

        foreach (var g in history)
        {
            string oppId = (g.Player1Id == userId) ? g.Player2Id : g.Player1Id;
            var opp = await _userManager.FindByIdAsync(oppId);

            bool iWon = g.WinnerUserId == userId;
            dto.HistoryGames.Add(new BattleshipHistoryRowDto
            {
                GameId = g.Id,
                OpponentUserName = opp?.UserName ?? "Desconocido",
                StartedAtUtc = g.StartedAtUtc,
                FinishedAtUtc = g.FinishedAtUtc ?? DateTime.UtcNow,
                TotalHours = ((g.FinishedAtUtc ?? DateTime.UtcNow) - g.StartedAtUtc).TotalHours,
                IWon = iWon,
                WinnerLabel = iWon ? "Yo" : (opp?.UserName ?? "Oponente")
            });
        }

        dto.TotalPlayed = history.Count;
        dto.Won = history.Count(x => x.WinnerUserId == userId);
        dto.Lost = history.Count(x => x.WinnerUserId != null && x.WinnerUserId != userId);

        return dto;
    }

    public async Task<CreateGameResultDto> CreateGameAsync(CreateGameRequestDto dto)
    {
        bool isFriend = await _context.Friendships.AnyAsync(f =>
            (f.UserId == dto.PlayerId && f.FriendId == dto.FriendId) ||
            (f.UserId == dto.FriendId && f.FriendId == dto.PlayerId));

        if (!isFriend)
        {
            throw new InvalidOperationException("Solo puede iniciar partidas con amigos.");
        }

        bool alreadyActive = await _context.BattleshipGames.AnyAsync(g =>
            g.Status == GameStatus.Active &&
            ((g.Player1Id == dto.PlayerId && g.Player2Id == dto.FriendId) ||
             (g.Player2Id == dto.PlayerId && g.Player1Id == dto.FriendId)));

        if (alreadyActive)
        {
            throw new InvalidOperationException("Ya tiene una partida activa con ese amigo.");
        }

        var game = new BattleshipGame
        {
            Player1Id = dto.PlayerId,
            Player2Id = dto.FriendId,
            StartedAtUtc = DateTime.UtcNow,
            LastMoveAtUtc = DateTime.UtcNow,
            Status = GameStatus.Active,
            Phase = GamePhase.Placement,
            CurrentTurnUserId = dto.PlayerId
        };

        _context.BattleshipGames.Add(game);
        await _context.SaveChangesAsync();

        return new CreateGameResultDto { GameId = game.Id };
    }

    private async Task Apply48HourRuleAsync(string userId)
    {
        var now = DateTime.UtcNow;
        var activeGames = await _context.BattleshipGames
            .Where(g => g.Status == GameStatus.Active && (g.Player1Id == userId || g.Player2Id == userId))
            .ToListAsync();

        foreach (var game in activeGames)
        {
            if (game.CurrentTurnUserId == null) { continue; }

            if ((now - game.LastMoveAtUtc).TotalHours >= 48)
            {
                string winnerId = (game.CurrentTurnUserId == game.Player1Id) ? game.Player2Id : game.Player1Id;

                game.Status = GameStatus.Finished;
                game.FinishedAtUtc = now;
                game.WinnerUserId = winnerId;
            }
        }

        await _context.SaveChangesAsync();
    }


public async Task<PlacementStateDto> GetPlacementStateAsync(int gameId, string userId)
{
    var game = await _context.BattleshipGames
        .Include(g => g.Ships)
        .FirstOrDefaultAsync(g => g.Id == gameId);

    if (game == null) { throw new InvalidOperationException("Partida no existe."); }
    if (game.Status != GameStatus.Active) { throw new InvalidOperationException("Partida finalizada."); }

    bool isP1 = game.Player1Id == userId;
    bool isP2 = game.Player2Id == userId;
    if (!isP1 && !isP2) { throw new InvalidOperationException("No perteneces a esta partida."); }

    bool iAmReady = isP1 ? game.Player1Ready : game.Player2Ready;
    bool oppReady = isP1 ? game.Player2Ready : game.Player1Ready;

    var required = new List<int> { 2, 3, 3, 4, 5 };

    var myShips = game.Ships.Where(s => s.OwnerUserId == userId).ToList();
    var placedLengths = myShips.Select(s => s.Length).ToList();

    var remaining = new List<int>(required);
    foreach (var len in placedLengths)
    {
        var idx = remaining.IndexOf(len);
        if (idx >= 0) { remaining.RemoveAt(idx); }
    }

    var myCells = myShips.SelectMany(s => ParseCells(s.CellsCsv)).Distinct().ToList();

    string msg =
        iAmReady
            ? (oppReady ? "Ambos listos. Ya puedes atacar." : "Tus barcos están listos. Esperando al otro jugador...")
            : "Coloca tus barcos (2,3,3,4,5).";

    return new PlacementStateDto
    {
        GameId = gameId,
        IAmReady = iAmReady,
        OpponentReady = oppReady,
        StatusMessage = msg,
        RemainingShipLengths = remaining,
        MyShipCells = myCells
    };
}

public async Task PlaceShipAsync(PlaceShipRequestDto dto)
{
    var game = await _context.BattleshipGames
        .Include(g => g.Ships)
        .FirstOrDefaultAsync(g => g.Id == dto.GameId);

    if (game == null) { throw new InvalidOperationException("Partida no existe."); }
    if (game.Status != GameStatus.Active) { throw new InvalidOperationException("Partida finalizada."); }
    if (game.Phase != GamePhase.Placement) { throw new InvalidOperationException("La fase de colocación ya terminó."); }

    bool isP1 = game.Player1Id == dto.UserId;
    bool isP2 = game.Player2Id == dto.UserId;
    if (!isP1 && !isP2) { throw new InvalidOperationException("No perteneces a esta partida."); }

    bool iAmReady = isP1 ? game.Player1Ready : game.Player2Ready;
    if (iAmReady) { throw new InvalidOperationException("Ya terminaste de colocar tus barcos."); }

    var required = new List<int> { 2, 3, 3, 4, 5 };
    if (!required.Contains(dto.ShipLength)) { throw new InvalidOperationException("Barco inválido."); }

    var myShips = game.Ships.Where(s => s.OwnerUserId == dto.UserId).ToList();
    var placed = myShips.Select(s => s.Length).ToList();

    int requiredCount = required.Count(x => x == dto.ShipLength);
    int placedCount = placed.Count(x => x == dto.ShipLength);
    if (placedCount >= requiredCount) { throw new InvalidOperationException("Ya colocaste ese tipo de barco."); }

    var newCells = ComputeShipCells(dto.StartCellIndex, dto.ShipLength, dto.Direction);
    if (newCells.Count != dto.ShipLength)
    {
        throw new InvalidOperationException("Combinación inválida: el barco se sale del tablero.");
    }

    var occupied = myShips.SelectMany(s => ParseCells(s.CellsCsv)).ToHashSet();
    if (newCells.Any(c => occupied.Contains(c)))
    {
        throw new InvalidOperationException("Debe cambiar la celda o la dirección, ya que con la combinación actual el barco quedaría posicionado encima de otro barco.");
    }

    game.Ships.Add(new BattleshipShip
    {
        GameId = game.Id,
        OwnerUserId = dto.UserId,
        Length = dto.ShipLength,
        CellsCsv = string.Join(",", newCells),
        IsSunk = false
    });

    var afterShips = game.Ships.Where(s => s.OwnerUserId == dto.UserId).ToList();
    bool done = HasAllRequiredShips(afterShips);

    if (done)
    {
        if (isP1) { game.Player1Ready = true; }
        if (isP2) { game.Player2Ready = true; }
    }

    if (game.Player1Ready && game.Player2Ready)
    {
        game.Phase = GamePhase.Attack;
        game.CurrentTurnUserId = game.Player1Id; 
        game.LastMoveAtUtc = DateTime.UtcNow;
    }

    await _context.SaveChangesAsync();
}

public async Task<AttackStateDto> GetAttackStateAsync(int gameId, string userId)
{
    var game = await _context.BattleshipGames
        .Include(g => g.Attacks)
        .FirstOrDefaultAsync(g => g.Id == gameId);

    if (game == null) { throw new InvalidOperationException("Partida no existe."); }

    bool isP1 = game.Player1Id == userId;
    bool isP2 = game.Player2Id == userId;
    if (!isP1 && !isP2) { throw new InvalidOperationException("No perteneces a esta partida."); }

    if (game.Status == GameStatus.Finished)
    {
        return new AttackStateDto
        {
            GameId = gameId,
            IsMyTurn = false,
            TurnMessage = "Partida finalizada.",
            GameFinished = true,
            WinnerUserId = game.WinnerUserId,
            MyAttackedCells = game.Attacks.Where(a => a.AttackerUserId == userId).Select(a => a.CellIndex).ToList(),
            MyHits = game.Attacks.Where(a => a.AttackerUserId == userId && a.Result == AttackResult.Hit).Select(a => a.CellIndex).ToList()
        };
    }

    if (game.Phase != GamePhase.Attack)
    {
        throw new InvalidOperationException("Aún no pueden atacar. Falta colocar barcos.");
    }

    bool myTurn = game.CurrentTurnUserId == userId;
    string msg = myTurn ? "Es tu turno de atacar." : "Aún no es tu turno. Refresca la pantalla.";

    var myAttacks = game.Attacks.Where(a => a.AttackerUserId == userId).ToList();

    return new AttackStateDto
    {
        GameId = gameId,
        IsMyTurn = myTurn,
        TurnMessage = msg,
        MyAttackedCells = myAttacks.Select(a => a.CellIndex).ToList(),
        MyHits = myAttacks.Where(a => a.Result == AttackResult.Hit).Select(a => a.CellIndex).ToList(),
        GameFinished = false
    };
}

public async Task AttackAsync(AttackRequestDto dto)
{
    var game = await _context.BattleshipGames
        .Include(g => g.Ships)
        .Include(g => g.Attacks)
        .FirstOrDefaultAsync(g => g.Id == dto.GameId);

    if (game == null) { throw new InvalidOperationException("Partida no existe."); }
    if (game.Status != GameStatus.Active) { throw new InvalidOperationException("Partida finalizada."); }
    if (game.Phase != GamePhase.Attack) { throw new InvalidOperationException("Aún no se puede atacar."); }
    if (game.CurrentTurnUserId != dto.UserId) { throw new InvalidOperationException("No es tu turno."); }

    string defenderId = (game.Player1Id == dto.UserId) ? game.Player2Id : game.Player1Id;

    bool already = game.Attacks.Any(a => a.AttackerUserId == dto.UserId && a.CellIndex == dto.CellIndex);
    if (already) { return; } 

    var defenderShips = game.Ships.Where(s => s.OwnerUserId == defenderId).ToList();
    bool hit = defenderShips.Any(s => ParseCells(s.CellsCsv).Contains(dto.CellIndex));

    game.Attacks.Add(new BattleshipAttack
    {
        GameId = game.Id,
        AttackerUserId = dto.UserId,
        DefenderUserId = defenderId,
        CellIndex = dto.CellIndex,
        Result = hit ? AttackResult.Hit : AttackResult.Miss,
        AttackedAtUtc = DateTime.UtcNow
    });

    var attackerHits = game.Attacks
        .Where(a => a.AttackerUserId == dto.UserId && a.Result == AttackResult.Hit)
        .Select(a => a.CellIndex)
        .ToHashSet();

    foreach (var ship in defenderShips)
    {
        var shipCells = ParseCells(ship.CellsCsv);
        if (shipCells.All(c => attackerHits.Contains(c)))
        {
            ship.IsSunk = true;
        }
    }

    bool defenderAllSunk = defenderShips.Count > 0 && defenderShips.All(s => s.IsSunk);
    if (defenderAllSunk)
    {
        game.Status = GameStatus.Finished;
        game.FinishedAtUtc = DateTime.UtcNow;
        game.WinnerUserId = dto.UserId;
    }
    else
    {
        game.CurrentTurnUserId = defenderId;
        game.LastMoveAtUtc = DateTime.UtcNow;
    }

    await _context.SaveChangesAsync();
}

public async Task<MyBoardDto> GetMyBoardAsync(int gameId, string userId)
{
    var game = await _context.BattleshipGames
        .Include(g => g.Ships)
        .Include(g => g.Attacks)
        .FirstOrDefaultAsync(g => g.Id == gameId);

    if (game == null) { throw new InvalidOperationException("Partida no existe."); }

    var myShips = game.Ships.Where(s => s.OwnerUserId == userId).ToList();
    var myCells = myShips.SelectMany(s => ParseCells(s.CellsCsv)).Distinct().ToList();

    var enemyHits = game.Attacks
        .Where(a => a.DefenderUserId == userId && a.Result == AttackResult.Hit)
        .Select(a => a.CellIndex)
        .ToList();

    return new MyBoardDto
    {
        GameId = gameId,
        MyShipCells = myCells,
        EnemyHitsOnMe = enemyHits
    };
}

public async Task SurrenderAsync(int gameId, string userId)
{
    var game = await _context.BattleshipGames.FirstOrDefaultAsync(g => g.Id == gameId);
    if (game == null) { throw new InvalidOperationException("Partida no existe."); }
    if (game.Status != GameStatus.Active) { return; }

    string winnerId = (game.Player1Id == userId) ? game.Player2Id : game.Player1Id;

    game.Status = GameStatus.Finished;
    game.FinishedAtUtc = DateTime.UtcNow;
    game.WinnerUserId = winnerId;

    await _context.SaveChangesAsync();
}


private static bool HasAllRequiredShips(List<BattleshipShip> ships)
{
    var required = new List<int> { 2, 3, 3, 4, 5 };
    var placed = ships.Select(s => s.Length).ToList();
    foreach (var len in required)
    {
        if (!placed.Remove(len)) { return false; }
    }
    return true;
}

private static List<int> ParseCells(string csv)
{
    if (string.IsNullOrWhiteSpace(csv)) { return new List<int>(); }
    return csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(x => int.Parse(x))
        .ToList();
}

private static List<int> ComputeShipCells(int start, int length, string direction)
{
    if (start < 0 || start > 143) { return new List<int>(); }
    int row = start / 12;
    int col = start % 12;

    int dr = 0, dc = 0;
    switch ((direction ?? "").Trim().ToLowerInvariant())
    {
        case "up": dr = -1; dc = 0; break;
        case "down": dr = 1; dc = 0; break;
        case "left": dr = 0; dc = -1; break;
        case "right": dr = 0; dc = 1; break;
        default: return new List<int>();
    }

    var cells = new List<int>();
    for (int i = 0; i < length; i++)
    {
        int r = row + (dr * i);
        int c = col + (dc * i);
        if (r < 0 || r >= 12 || c < 0 || c >= 12) { return new List<int>(); }
        cells.Add(r * 12 + c);
    }
    return cells;
}


}
using AutoMapper;
using LinkUp.Application.Interfaces;
using LinkUp.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LinkUp.Web.ViewModels.Battleship;
using LinkUp.Application.DTOs.Battleship;
using LinkUp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LinkUp.Web.Controllers;

[Authorize]
public class BattleshipController : Controller
{
    private readonly IBattleshipService _service;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;

    public BattleshipController(IBattleshipService service, IMapper mapper, UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    {
        _service = service;
        _mapper = mapper;
        _userManager = userManager;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        var dto = await _service.GetIndexAsync(me.Id);
        var vm = _mapper.Map<BattleshipIndexVm>(dto);

        return View(vm);
    }

    public async Task<IActionResult> New(string? search)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        // amigos: usando Friendship simple
        var friendIds = await _db.Friendships
            .Where(f => f.UserId == me.Id)
            .Select(f => f.FriendId)
            .ToListAsync();

        var friends = await _db.Users
            .Where(u => friendIds.Contains(u.Id))
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            friends = friends
                .Where(u => (u.UserName ?? "").Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // excluir con partida activa
        var activePairs = await _db.BattleshipGames
            .Where(g => g.Status == Domain.Entities.Battleship.GameStatus.Active &&
                        (g.Player1Id == me.Id || g.Player2Id == me.Id))
            .Select(g => new { g.Player1Id, g.Player2Id })
            .ToListAsync();

        friends = friends.Where(f =>
        {
            bool hasActive = activePairs.Any(p =>
                (p.Player1Id == me.Id && p.Player2Id == f.Id) ||
                (p.Player2Id == me.Id && p.Player1Id == f.Id));
            return !hasActive;
        }).ToList();

        var vm = new StartGameVm
        {
            Search = search,
            Friends = friends.Select(f => new FriendPickVm
            {
                UserId = f.Id,
                UserName = f.UserName ?? "",
                PhotoUrl = f.PhotoUrl
            }).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StartGameVm vm)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(New), new { search = vm.Search });
        }

        try
        {
            var dto = _mapper.Map<CreateGameRequestDto>(vm);
            dto.PlayerId = me.Id;

            var result = await _service.CreateGameAsync(dto);

            // Para mañana: te deja “juego creado” y luego implementas placement/attack
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(New), new { search = vm.Search });
        }
    }

    public async Task<IActionResult> Play(int gameId)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        try
        {
            // si todavía es placement para mí => Placement view
            var placement = await _service.GetPlacementStateAsync(gameId, me.Id);
            if (!placement.IAmReady)
            {
                return View("Placement", placement);
            }

            // si yo listo pero el otro no
            if (placement.IAmReady && !placement.OpponentReady)
            {
                return View("Waiting", placement);
            }

            // ambos listos => Attack
            var attack = await _service.GetAttackStateAsync(gameId, me.Id);
            return View("Attack", attack);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceShip(PlaceShipRequestDto dto)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        try
        {
            dto.UserId = me.Id;
            await _service.PlaceShipAsync(dto);
            return RedirectToAction(nameof(Play), new { gameId = dto.GameId });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Play), new { gameId = dto.GameId });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Attack(AttackRequestDto dto)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        try
        {
            dto.UserId = me.Id;
            await _service.AttackAsync(dto);
            return RedirectToAction(nameof(Play), new { gameId = dto.GameId });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Play), new { gameId = dto.GameId });
        }
    }

    public async Task<IActionResult> MyBoard(int gameId)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        var dto = await _service.GetMyBoardAsync(gameId, me.Id);
        return View(dto);
    }

    public async Task<IActionResult> Surrender(int gameId)
    {
        return View(gameId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SurrenderConfirm(int gameId)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        await _service.SurrenderAsync(gameId, me.Id);
        return RedirectToAction(nameof(Index));
    }



}
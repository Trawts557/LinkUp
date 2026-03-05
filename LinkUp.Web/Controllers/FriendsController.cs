using LinkUp.Application.DTOs.Friends;
using LinkUp.Application.Interfaces;
using LinkUp.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUp.Web.Controllers;

[Authorize]
public class FriendsController : Controller
{
    private readonly IFriendService _friends;
    private readonly UserManager<ApplicationUser> _userManager;

    public FriendsController(IFriendService friends, UserManager<ApplicationUser> userManager)
    {
        _friends = friends;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        var results = await _friends.SearchUsersAsync(me.Id, search);

        var suggestions = string.IsNullOrWhiteSpace(search)
            ? results.Take(12).ToList()
            : new List<FriendRowDto>();

        var vm = new LinkUp.Web.ViewModels.Friends.FriendsIndexVm
        {
            Search = search,
            Friends = await _friends.GetFriendsAsync(me.Id),
            Requests = await _friends.GetRequestsAsync(me.Id),
            SearchResults = results,
            Suggestions = suggestions
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string toUserId)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        try
        {
            await _friends.SendRequestAsync(new SendFriendRequestDto
            {
                FromUserId = me.Id,
                ToUserId = toUserId
            });
            TempData["Ok"] = "Solicitud enviada.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int requestId)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        try
        {
            await _friends.AcceptRequestAsync(requestId, me.Id);
            TempData["Ok"] = "Solicitud aceptada. Ya son amigos.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int requestId)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        try
        {
            await _friends.RejectRequestAsync(requestId, me.Id);
            TempData["Ok"] = "Solicitud rechazada.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
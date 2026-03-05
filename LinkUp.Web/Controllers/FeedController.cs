using LinkUp.Application.DTOs.Feed;
using LinkUp.Application.Interfaces;
using LinkUp.Infrastructure.Identity;
using LinkUp.Web.ViewModels.Feed;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUp.Web.Controllers;

[Authorize]
public class FeedController : Controller
{
    private readonly IFeedService _feed;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public FeedController(IFeedService feed, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        _feed = feed;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        var vm = new LinkUp.Web.ViewModels.Feed.FeedIndexVm
        {
            CurrentUserId = me.Id,
            Posts = await _feed.GetMyFeedAsync(me.Id)
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreatePostVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePostVm vm)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        string? imagePath = null;
        if (vm.Image != null && vm.Image.Length > 0)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "posts");
            Directory.CreateDirectory(uploadsDir);

            var ext = Path.GetExtension(vm.Image.FileName);
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var full = Path.Combine(uploadsDir, fileName);

            using var fs = new FileStream(full, FileMode.Create);
            await vm.Image.CopyToAsync(fs);

            imagePath = $"/uploads/posts/{fileName}";
        }

        try
        {
            await _feed.CreatePostAsync(new CreatePostDto
            {
                UserId = me.Id,
                Content = vm.Content,
                YouTubeUrl = vm.YouTubeUrl,
                ImagePath = imagePath
            });

            TempData["Ok"] = "Publicación creada.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return View(vm);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int postId)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        try
        {
            await _feed.DeletePostAsync(postId, me.Id);
            TempData["Ok"] = "Publicación eliminada.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

}
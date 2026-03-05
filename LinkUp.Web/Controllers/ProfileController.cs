using LinkUp.Infrastructure.Identity;
using LinkUp.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUp.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public ProfileController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        _userManager = userManager;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        var vm = new EditProfileVm
        {
            FirstName = me.FirstName,
            LastName = me.LastName,
            PhoneNumber = me.PhoneNumber ?? "",
            CurrentPhotoUrl = me.PhotoUrl
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(EditProfileVm vm)
    {
        var me = await _userManager.GetUserAsync(User);
        if (me == null) { return Challenge(); }

        // Validación requerida (menos foto y password)
        if (!ModelState.IsValid)
        {
            vm.CurrentPhotoUrl = me.PhotoUrl;
            return View("Index", vm);
        }

        me.FirstName = vm.FirstName.Trim();
        me.LastName = vm.LastName.Trim();
        me.PhoneNumber = vm.PhoneNumber.Trim();

        if (vm.Photo != null && vm.Photo.Length > 0)
        {
            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploads);

            var ext = Path.GetExtension(vm.Photo.FileName);
            var fileName = $"profile_{me.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";
            var fullPath = Path.Combine(uploads, fileName);

            using (var stream = System.IO.File.Create(fullPath))
            {
                await vm.Photo.CopyToAsync(stream);
            }

            me.PhotoUrl = $"/uploads/{fileName}";
        }

        if (!string.IsNullOrWhiteSpace(vm.NewPassword))
        {
            if (vm.NewPassword != vm.ConfirmNewPassword)
            {
                ModelState.AddModelError(nameof(vm.ConfirmNewPassword), "Las contraseñas no coinciden.");
                vm.CurrentPhotoUrl = me.PhotoUrl;
                return View("Index", vm);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(me);
            var passResult = await _userManager.ResetPasswordAsync(me, token, vm.NewPassword);

            if (!passResult.Succeeded)
            {
                foreach (var err in passResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
                vm.CurrentPhotoUrl = me.PhotoUrl;
                return View("Index", vm);
            }
        }

        var result = await _userManager.UpdateAsync(me);
        if (!result.Succeeded)
        {
            foreach (var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }
            vm.CurrentPhotoUrl = me.PhotoUrl;
            return View("Index", vm);
        }

        TempData["Success"] = "Perfil actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
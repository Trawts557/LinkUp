using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LinkUp.Web.ViewModels.Profile;

public class EditProfileVm
{
    [Required(ErrorMessage = "Nombre es requerido.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Apellido es requerido.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Teléfono es requerido.")]
    public string PhoneNumber { get; set; } = string.Empty;

    public string? CurrentPhotoUrl { get; set; }

    public IFormFile? Photo { get; set; }

    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "La contraseña y confirmar contraseña no coinciden.")]
    public string? ConfirmNewPassword { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace LinkUp.Web.ViewModels.Account;

public class LoginVm
{
    [Required]
    public string EmailOrUsername { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
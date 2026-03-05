using Microsoft.AspNetCore.Identity;

namespace LinkUp.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;  

    public string? PhotoUrl { get; set; }                   // ruta en wwwroot/uploads
}
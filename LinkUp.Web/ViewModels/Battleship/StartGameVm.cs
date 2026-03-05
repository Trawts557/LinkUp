using System.ComponentModel.DataAnnotations;

namespace LinkUp.Web.ViewModels.Battleship;

public class StartGameVm
{
    public string? Search { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un amigo.")]
    public string SelectedFriendUserId { get; set; } = string.Empty;

    public List<FriendPickVm> Friends { get; set; } = new();
}

public class FriendPickVm
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
}
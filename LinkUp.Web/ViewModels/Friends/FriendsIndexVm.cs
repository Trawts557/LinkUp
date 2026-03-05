using LinkUp.Application.DTOs.Friends;

namespace LinkUp.Web.ViewModels.Friends;

public class FriendsIndexVm
{
    public string? Search { get; set; }

    public List<FriendRowDto> SearchResults { get; set; } = new();
    public List<FriendRowDto> Friends { get; set; } = new();

    public FriendRequestsDto Requests { get; set; } = new();

    public List<FriendRowDto> Suggestions { get; set; } = new();
}
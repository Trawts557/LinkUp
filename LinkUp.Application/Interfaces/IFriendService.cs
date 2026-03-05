using LinkUp.Application.DTOs.Friends;

namespace LinkUp.Application.Interfaces;

public interface IFriendService
{
    Task<List<FriendRowDto>> GetFriendsAsync(string userId);

    Task<FriendRequestsDto> GetRequestsAsync(string userId);

    Task<List<FriendRowDto>> SearchUsersAsync(string currentUserId, string? q);

    Task SendRequestAsync(SendFriendRequestDto dto);

    Task AcceptRequestAsync(int requestId, string userId);

    Task RejectRequestAsync(int requestId, string userId);
}
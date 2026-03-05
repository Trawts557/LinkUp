namespace LinkUp.Application.DTOs.Friends;

public class FriendRowDto
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
}

public class FriendRequestsDto
{
    public List<FriendRequestRowDto> Incoming { get; set; } = new();
    public List<FriendRequestRowDto> Outgoing { get; set; } = new();
}

public class FriendRequestRowDto
{
    public int RequestId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class SendFriendRequestDto
{
    public string FromUserId { get; set; } = string.Empty;
    public string ToUserId { get; set; } = string.Empty;
}
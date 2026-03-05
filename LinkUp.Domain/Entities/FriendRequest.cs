namespace LinkUp.Domain.Entities;

public enum FriendRequestStatus
{
    Pending = 1,
    Accepted = 2,
    Rejected = 3
}

public class FriendRequest
{
    public int Id { get; set; }

    public string FromUserId { get; set; } = string.Empty;
    public string ToUserId { get; set; } = string.Empty;

    public FriendRequestStatus Status { get; set; } = FriendRequestStatus.Pending;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAtUtc { get; set; }
}
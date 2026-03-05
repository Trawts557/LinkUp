namespace LinkUp.Domain.Entities;

public class Friendship
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public string FriendId { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
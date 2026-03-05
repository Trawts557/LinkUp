namespace LinkUp.Domain.Entities.Feed;

public class Post
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string? YouTubeUrl { get; set; }

    public string? ImagePath { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
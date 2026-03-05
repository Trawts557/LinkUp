public class PostRowDto
{
    public int PostId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string? UserPhotoUrl { get; set; }

    public string Content { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public string? YouTubeEmbedUrl { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
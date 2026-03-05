namespace LinkUp.Application.DTOs.Feed;

public class CreatePostDto
{
    public string UserId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? YouTubeUrl { get; set; }
    public string? ImagePath { get; set; }
}
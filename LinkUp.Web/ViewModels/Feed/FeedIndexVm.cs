using System.ComponentModel.DataAnnotations;
using LinkUp.Application.DTOs.Feed;

namespace LinkUp.Web.ViewModels.Feed;

public class FeedIndexVm
{
    public List<PostRowDto> Posts { get; set; } = new();
    public string CurrentUserId { get; set; } = string.Empty;

}

public class CreatePostVm
{
    [Required(ErrorMessage = "Escribe algo.")]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? YouTubeUrl { get; set; }

    public IFormFile? Image { get; set; }
}
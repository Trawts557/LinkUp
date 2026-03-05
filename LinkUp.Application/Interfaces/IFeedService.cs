using LinkUp.Application.DTOs.Feed;

namespace LinkUp.Application.Interfaces;

public interface IFeedService
{
    Task<List<PostRowDto>> GetMyFeedAsync(string userId);
    Task CreatePostAsync(CreatePostDto dto);
    Task DeletePostAsync(int postId, string userId);
} 
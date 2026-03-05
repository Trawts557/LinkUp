using LinkUp.Application.DTOs.Feed;
using LinkUp.Application.Interfaces;
using LinkUp.Domain.Entities;
using LinkUp.Domain.Entities.Feed;
using LinkUp.Infrastructure.Identity;
using LinkUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LinkUp.Infrastructure.Services;

public class FeedService : IFeedService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public FeedService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<List<PostRowDto>> GetMyFeedAsync(string userId)
    {
        var friendIds = await _db.Friendships
            .Where(f => f.UserId == userId)
            .Select(f => f.FriendId)
            .ToListAsync();

        var allowedIds = friendIds.Append(userId).ToList();

        var posts = await _db.Posts
            .Where(p => allowedIds.Contains(p.UserId))
            .OrderByDescending(p => p.CreatedAtUtc)
            .Take(50)
            .ToListAsync();

        var users = await _db.Users
            .Where(u => allowedIds.Contains(u.Id))
            .ToListAsync();

        string? ToEmbed(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;

            var u = url.Trim();

            string? id = null;

            var watch = "watch?v=";
            var idx = u.IndexOf(watch, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                id = u[(idx + watch.Length)..];
                var amp = id.IndexOf('&');
                if (amp >= 0) id = id[..amp];
            }
            else if (u.Contains("youtu.be/", StringComparison.OrdinalIgnoreCase))
            {
                var p = u.Split("youtu.be/", StringSplitOptions.RemoveEmptyEntries);
                if (p.Length > 1) id = p[1].Split('?', '&')[0];
            }

            if (string.IsNullOrWhiteSpace(id)) return null;
            return $"https://www.youtube.com/embed/{id}";
        }

        return posts.Select(p =>
        {
            var user = users.FirstOrDefault(x => x.Id == p.UserId);
            return new PostRowDto
            {
                PostId = p.Id,
                UserId = p.UserId,
                UserName = user?.UserName ?? "Desconocido",
                UserPhotoUrl = user?.PhotoUrl,
                Content = p.Content,
                YouTubeEmbedUrl = ToEmbed(p.YouTubeUrl),
                ImagePath = p.ImagePath,
                CreatedAtUtc = p.CreatedAtUtc
            };
        }).ToList();
    }

    public async Task CreatePostAsync(CreatePostDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
        {
            throw new InvalidOperationException("El contenido es requerido.");
        }

        _db.Posts.Add(new Post
        {
            UserId = dto.UserId,
            Content = dto.Content.Trim(),
            YouTubeUrl = string.IsNullOrWhiteSpace(dto.YouTubeUrl) ? null : dto.YouTubeUrl.Trim(),
            ImagePath = dto.ImagePath
        });

        await _db.SaveChangesAsync();
    }

    public async Task DeletePostAsync(int postId, string userId)
    {
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == postId);
        if (post == null) { return; }

        if (post.UserId != userId)
        {
            throw new InvalidOperationException("No puedes borrar una publicación que no es tuya.");
        }

        _db.Posts.Remove(post);
        await _db.SaveChangesAsync();
    }

}
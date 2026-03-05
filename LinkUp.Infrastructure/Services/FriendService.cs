using LinkUp.Application.DTOs.Friends;
using LinkUp.Application.Interfaces;
using LinkUp.Domain.Entities;
using LinkUp.Infrastructure.Identity;
using LinkUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LinkUp.Infrastructure.Services;

public class FriendService : IFriendService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public FriendService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<List<FriendRowDto>> GetFriendsAsync(string userId)
    {
        var ids = await _db.Friendships
            .Where(f => f.UserId == userId)
            .Select(f => f.FriendId)
            .ToListAsync();

        var users = await _db.Users.Where(u => ids.Contains(u.Id)).ToListAsync();

        return users.Select(u => new FriendRowDto
        {
            UserId = u.Id,
            UserName = u.UserName ?? "",
            PhotoUrl = u.PhotoUrl
        }).ToList();
    }

    public async Task<FriendRequestsDto> GetRequestsAsync(string userId)
    {
        var incoming = await _db.FriendRequests
            .Where(r => r.ToUserId == userId && r.Status == FriendRequestStatus.Pending)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync();

        var outgoing = await _db.FriendRequests
            .Where(r => r.FromUserId == userId && r.Status == FriendRequestStatus.Pending)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync();

        async Task<FriendRequestRowDto> MapAsync(FriendRequest r, bool otherIsFrom)
        {
            string otherId = otherIsFrom ? r.FromUserId : r.ToUserId;
            var u = await _userManager.FindByIdAsync(otherId);

            return new FriendRequestRowDto
            {
                RequestId = r.Id,
                UserId = otherId,
                UserName = u?.UserName ?? "Desconocido",
                PhotoUrl = u?.PhotoUrl,
                CreatedAtUtc = r.CreatedAtUtc
            };
        }

        var dto = new FriendRequestsDto();
        foreach (var r in incoming) dto.Incoming.Add(await MapAsync(r, otherIsFrom: true));
        foreach (var r in outgoing) dto.Outgoing.Add(await MapAsync(r, otherIsFrom: false));
        return dto;
    }

    public async Task SendRequestAsync(SendFriendRequestDto dto)
    {
        if (dto.FromUserId == dto.ToUserId) throw new InvalidOperationException("No puedes agregarte a ti mismo.");

        bool alreadyFriends = await _db.Friendships.AnyAsync(f => f.UserId == dto.FromUserId && f.FriendId == dto.ToUserId);
        if (alreadyFriends) throw new InvalidOperationException("Ya son amigos.");

        bool pendingEitherWay = await _db.FriendRequests.AnyAsync(r =>
            r.Status == FriendRequestStatus.Pending &&
            ((r.FromUserId == dto.FromUserId && r.ToUserId == dto.ToUserId) ||
             (r.FromUserId == dto.ToUserId && r.ToUserId == dto.FromUserId)));

        if (pendingEitherWay) throw new InvalidOperationException("Ya existe una solicitud pendiente.");

        _db.FriendRequests.Add(new FriendRequest
        {
            FromUserId = dto.FromUserId,
            ToUserId = dto.ToUserId,
            Status = FriendRequestStatus.Pending
        });

        await _db.SaveChangesAsync();
    }

    public async Task AcceptRequestAsync(int requestId, string userId)
    {
        var req = await _db.FriendRequests.FirstOrDefaultAsync(r => r.Id == requestId);
        if (req == null) throw new InvalidOperationException("Solicitud no existe.");
        if (req.ToUserId != userId) throw new InvalidOperationException("No puedes aceptar esta solicitud.");
        if (req.Status != FriendRequestStatus.Pending) return;

        req.Status = FriendRequestStatus.Accepted;
        req.RespondedAtUtc = DateTime.UtcNow;

        bool exists1 = await _db.Friendships.AnyAsync(f => f.UserId == req.FromUserId && f.FriendId == req.ToUserId);
        bool exists2 = await _db.Friendships.AnyAsync(f => f.UserId == req.ToUserId && f.FriendId == req.FromUserId);

        if (!exists1) _db.Friendships.Add(new Friendship { UserId = req.FromUserId, FriendId = req.ToUserId });
        if (!exists2) _db.Friendships.Add(new Friendship { UserId = req.ToUserId, FriendId = req.FromUserId });

        await _db.SaveChangesAsync();
    }

    public async Task RejectRequestAsync(int requestId, string userId)
    {
        var req = await _db.FriendRequests.FirstOrDefaultAsync(r => r.Id == requestId);
        if (req == null) throw new InvalidOperationException("Solicitud no existe.");
        if (req.ToUserId != userId) throw new InvalidOperationException("No puedes rechazar esta solicitud.");
        if (req.Status != FriendRequestStatus.Pending) return;

        req.Status = FriendRequestStatus.Rejected;
        req.RespondedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
    public async Task<List<FriendRowDto>> SearchUsersAsync(string currentUserId, string? q)
    {
        q = (q ?? string.Empty).Trim();
        var hasQuery = !string.IsNullOrWhiteSpace(q);
        var lower = q.ToLowerInvariant();

        var friendIds = await _db.Friendships
            .Where(f => f.UserId == currentUserId)
            .Select(f => f.FriendId)
            .ToListAsync();

        var pendingIds = await _db.FriendRequests
            .Where(r => r.Status == FriendRequestStatus.Pending &&
                        (r.FromUserId == currentUserId || r.ToUserId == currentUserId))
            .Select(r => r.FromUserId == currentUserId ? r.ToUserId : r.FromUserId)
            .Distinct()
            .ToListAsync();

        var query = _db.Users.AsQueryable();

        query = query.Where(u =>
            u.Id != currentUserId &&
            !friendIds.Contains(u.Id) &&
            !pendingIds.Contains(u.Id));

        if (hasQuery)
        {
            query = query.Where(u => (u.UserName ?? "").ToLower().Contains(lower));
        }

        var take = hasQuery ? 20 : 12;

        var users = await query
            .OrderBy(u => u.UserName)
            .Take(take)
            .ToListAsync();

        return users.Select(u => new FriendRowDto
        {
            UserId = u.Id,
            UserName = u.UserName ?? "",
            PhotoUrl = u.PhotoUrl
        }).ToList();
    }

}
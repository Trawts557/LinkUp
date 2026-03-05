using LinkUp.Domain.Entities;
using LinkUp.Domain.Entities.Battleship;
using LinkUp.Domain.Entities.Feed;
using LinkUp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LinkUp.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Friendship> Friendships { get; set; }

    public DbSet<BattleshipGame> BattleshipGames { get; set; }
    public DbSet<BattleshipShip> BattleshipShips { get; set; }
    public DbSet<BattleshipAttack> BattleshipAttacks { get; set; }
    public DbSet<FriendRequest> FriendRequests { get; set; }
    public DbSet<Post> Posts { get; set; }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BattleshipGame>()
            .HasMany(g => g.Ships)
            .WithOne(s => s.Game)
            .HasForeignKey(s => s.GameId);

        builder.Entity<BattleshipGame>()
            .HasMany(g => g.Attacks)
            .WithOne(a => a.Game)
            .HasForeignKey(a => a.GameId);

        builder.Entity<BattleshipAttack>()
            .HasIndex(a => new { a.GameId, a.AttackerUserId, a.CellIndex })
            .IsUnique();

        builder.Entity<FriendRequest>()
            .HasIndex(fr => new { fr.FromUserId, fr.ToUserId, fr.Status })
            .IsUnique();

    }
}
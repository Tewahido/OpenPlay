using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Entities;
using System.Reflection;

namespace OpenPlay_API.Infrastructure.Data;

public partial class OpenPlayDbContext(DbContextOptions<OpenPlayDbContext> options) : DbContext(options)
{
    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<GamePlayer> GamePlayers { get; set; }

    public virtual DbSet<GameType> GameTypes { get; set; }

    public virtual DbSet<MatchField> MatchFields { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

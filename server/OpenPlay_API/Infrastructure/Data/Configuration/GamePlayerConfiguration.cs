using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Infrastructure.Data.Configuration;

public class GamePlayerConfiguration : IEntityTypeConfiguration<GamePlayer>
{
    public void Configure(EntityTypeBuilder<GamePlayer> builder)
    {
        builder.HasKey(e => e.GamePlayerId).HasName("PK__GamePlay__2D47DF8E2C81676F");

        builder.ToTable("GamePlayer");

        builder.Property(e => e.GamePlayerId).HasDefaultValueSql("(newid())");

        builder.HasOne(d => d.Game).WithMany(p => p.GamePlayers)
            .HasForeignKey(d => d.GameId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK__GamePlaye__GameI__628FA481");

        builder.HasOne(d => d.User).WithMany(p => p.GamePlayers)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK__GamePlaye__UserI__6383C8BA");
    }
}

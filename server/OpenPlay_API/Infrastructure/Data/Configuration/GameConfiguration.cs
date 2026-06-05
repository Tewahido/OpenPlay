using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Infrastructure.Data.Configuration;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(e => e.GameId).HasName("PK__Game__2AB897FD907E78CB");

        builder.ToTable("Game");

        builder.Property(e => e.GameId).HasDefaultValueSql("(newid())");

        builder.HasOne(d => d.MatchField).WithMany(p => p.Games)
            .HasForeignKey(d => d.MatchFieldId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK__Game__MatchField__571DF1D5");
    }
}

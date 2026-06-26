using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Infrastructure.Data.Configuration;

public class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.HasKey(e => e.RatingId).HasName("PK__Rating__FCCDF87CA47F9EF8");

        builder.ToTable("Rating");

        builder.Property(e => e.RatingId).HasDefaultValueSql("(newid())");

        builder.Property(e => e.Rating1).HasColumnName("Rating");

        builder.HasOne(d => d.GamePlayer).WithMany(p => p.Ratings)
            .HasForeignKey(d => d.GamePlayerId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK__Rating__GamePlay__68487DD7");

        builder.HasOne(d => d.User).WithMany(p => p.Ratings)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK__Rating__UserId__6754599E");
    }
}

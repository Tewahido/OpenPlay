using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Infrastructure.Data.Configuration;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(e => e.RefreshTokenId).HasName("PK__RefreshT__F5845E399768D315");

        builder.ToTable("RefreshToken");

        builder.Property(e => e.RefreshTokenId).HasDefaultValueSql("(newid())");

        builder.Property(e => e.Token).IsUnicode(false);

        builder.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK__RefreshTo__UserI__4D94879B");
    }
}

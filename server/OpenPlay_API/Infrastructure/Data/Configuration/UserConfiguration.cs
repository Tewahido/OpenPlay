using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Infrastructure.Data.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C3DC89451");

        builder.Property(e => e.UserId).HasDefaultValueSql("(newid())");

        builder.Property(e => e.Email)
            .HasMaxLength(50)
            .IsUnicode(false);
        
        builder.Property(e => e.FullName)
            .HasMaxLength(150)
            .IsUnicode(false);
        
        builder.Property(e => e.Password).IsUnicode(false);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Infrastructure.Data.Configuration;

public class GameTypeConfiguration : IEntityTypeConfiguration<GameType>
{
    public void Configure(EntityTypeBuilder<GameType> builder)
    {
        builder.HasKey(e => e.GameTypeId).HasName("PK__GameType__B5BCC1F64AEFBDD2");

        builder.ToTable("GameType");

        builder.Property(e => e.Name)
            .HasMaxLength(50)
            .IsUnicode(false);
    }
}

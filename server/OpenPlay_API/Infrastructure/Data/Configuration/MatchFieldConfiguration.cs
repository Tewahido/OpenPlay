using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Infrastructure.Data.Configuration;

public class MatchFieldConfiguration : IEntityTypeConfiguration<MatchField>
{
    public void Configure(EntityTypeBuilder<MatchField> builder)
    {
        builder.HasKey(e => e.MatchFieldId).HasName("PK__MatchFie__18A93288D1F68BB6");

        builder.ToTable("MatchField");

        builder.Property(e => e.MatchFieldId).HasDefaultValueSql("(newid())");

        builder.Property(e => e.Address)
            .HasMaxLength(200)
            .IsUnicode(false);
        
        builder.Property(e => e.Name)
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.HasOne(d => d.GameType).WithMany(p => p.MatchFields)
            .HasForeignKey(d => d.GameTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK__MatchFiel__GameT__534D60F1");
    }
}

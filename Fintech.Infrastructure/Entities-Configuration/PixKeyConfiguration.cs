using Fintech.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fintech.Infrastructure.Entities_Configuration;

public class PixKeyConfiguration : IEntityTypeConfiguration<PixKeyEntyti>
{
    public void Configure(EntityTypeBuilder<PixKeyEntyti> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.KeyType)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(p => p.KeyValue)
            .IsRequired()
            .HasConversion<string>();
        builder.Property(p => p.UserId)
            .IsRequired();
        builder.HasOne(p => p.User)
            .WithMany(u => u.PixKeys)
            .HasForeignKey(p => p.UserId);
        builder.Property(p => p.IsActived)
            .IsRequired();
        builder.Property(p => p.CreatedAt)
           .IsRequired();
    }
}

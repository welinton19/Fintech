using Fintech.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fintech.Infrastructure.Entities_Configuration;

public class AcountConfiguration : IEntityTypeConfiguration<Acount>
{
    public void Configure(EntityTypeBuilder<Acount> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Balance)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        builder.Property(a => a.Currency)
            .IsRequired()
            .HasMaxLength(3);
        builder.Property(a => a.UserId)
            .IsRequired();
        builder.HasOne(a => a.user)
            .WithMany(u => u.Acounts)
            .HasForeignKey(a => a.UserId);
    }
}

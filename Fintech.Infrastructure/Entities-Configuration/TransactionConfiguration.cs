using Fintech.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Fintech.Infrastructure.Entities_Configuration;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(t => t.DescriptionTransation)
            .HasMaxLength(500);

        builder.Property(t => t.DateTransation)
            .IsRequired();

        builder.Property(t => t.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(t => t.Status)
            .IsRequired()
            .HasConversion<string>(); 

        builder.Property(t => t.AcountId)
            .IsRequired();

        
        builder.HasOne(t => t.Acount)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AcountId);
    }
}


using Fintech.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fintech.Infrastructure.Entities_Configuration;

public class CryptoTransactionConfiguration : IEntityTypeConfiguration<CryptoTransaction>
{
    public void Configure(EntityTypeBuilder<CryptoTransaction> builder)
    {
        builder.HasKey(ct => ct.Id);
        builder.Property(ct => ct.CryptoAmount)
            .IsRequired()
            .HasColumnType("decimal(18,8)");
        builder.Property(ct => ct.FiatAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        builder.Property(ct => ct.QuotePrice)
            .IsRequired()
            .HasColumnType("decimal(18,8)");
        builder.Property(ct => ct.FiatCurrency)
            .IsRequired()
            .HasMaxLength(3);
        builder.Property(ct => ct.Type)
            .IsRequired()
            .HasConversion<string>();
        builder.Property(ct => ct.ExecutedAt)
            .IsRequired();
        builder.HasOne(ct => ct.Wallet)
            .WithMany(w => w.CryptoTransactions)
            .HasForeignKey(ct => ct.WalletId);
    }
}

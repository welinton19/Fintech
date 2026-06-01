namespace Fintech.Infrastructure.Entities_Configuration;

using Fintech.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CryptoWalletConfiguration : IEntityTypeConfiguration<CryptoWallet>
{
    public void Configure(EntityTypeBuilder<CryptoWallet> builder)
    {
        builder.HasKey(cw => cw.Id);
        builder.Property(cw => cw.Balance)
            .IsRequired()
            .HasColumnType("decimal(18,8)");
        builder.Property(cw => cw.Symbol)
            .IsRequired()
            .HasMaxLength(3);
        builder.Property(cw => cw.UserId)
            .IsRequired();
        builder.Property(cw => cw.WalletAdress)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(cw => cw.CreatedAt)
            .IsRequired();
    }
}

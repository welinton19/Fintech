using Fintech.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fintech.Domain.Entities;

public class CryptoTransaction
{
    public long Id { get; set; }
    public long WalletId { get; set; }
    public long? LinkedTransactionId { get; set; }
    public decimal CryptoAmount { get; set; }
    public decimal FiatAmount { get; set; }
    public decimal QuotePrice { get; set; }
    public string FiatCurrency { get; set; }
    public CryptoTransactionType Type { get; set; }
    public DateOnly ExecutedAt { get; set; }
    public CryptoWallet Wallet { get; set; }

    public CryptoTransaction()
    {
        
    }

    public CryptoTransaction(
        long id, 
        long walletId, 
        long linkedTransactionId, 
        decimal cryptoAmount, 
        decimal fiatAmount, 
        decimal quotePrice, 
        string fiatCurrency,
        CryptoTransactionType type,
        CryptoWallet wallet
        )
    {
        Id = id;
        WalletId = walletId;
        LinkedTransactionId = linkedTransactionId;
        CryptoAmount = cryptoAmount;
        FiatAmount = fiatAmount;
        QuotePrice = quotePrice;
        FiatCurrency = fiatCurrency; 
        Type = type;
        Wallet = wallet;
    }
}

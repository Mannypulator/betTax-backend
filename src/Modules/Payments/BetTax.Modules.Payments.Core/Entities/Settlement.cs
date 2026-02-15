using System;

namespace BetTax.Modules.Payments.Core.Entities;

public class Settlement : BaseEntity
{
    public string TransactionReference { get; set; } = string.Empty; // From Taxation Module
    public decimal Amount { get; set; }
    public string StateCode { get; set; } = string.Empty;
    public string DestinationAccount { get; set; } = string.Empty;
    public SettlementStatus Status { get; set; } = SettlementStatus.Pending;
    public string? GatewayReference { get; set; } // Reference from Paystack/Interswitch
}

public enum SettlementStatus { Pending, Processing, Completed, Failed }

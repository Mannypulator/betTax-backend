using System;
using BetTax.Shared.Core.Entities;

namespace BetTax.Modules.Taxation.Core.Entities;

public class TaxLog : BaseEntity
{
    public string PlayerId { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;
    public decimal GrossWinnings { get; set; }
    public decimal TaxAmount { get; set; }
    public string PlatformReference { get; set; } = string.Empty; // Unique ID from Bet9ja
    public string ReceiptNumber { get; set; } = string.Empty; // Our generated ID
}

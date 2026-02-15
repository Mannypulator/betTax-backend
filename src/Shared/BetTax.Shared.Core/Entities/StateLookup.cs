using System;

namespace BetTax.Shared.Core.Entities;

public class StateLookup
{
    public string Code { get; set; } = string.Empty; // e.g., "LA"
    public string Name { get; set; } = string.Empty; // e.g., "Lagos" [cite: 47]
    public decimal ResidentRate { get; set; } = 0.05m; // 5% [cite: 14, 91]
    public decimal NonResidentRate { get; set; } = 0.15m; // 15% [cite: 14, 91]
    public string CollectionAccount { get; set; } = string.Empty; // State IGR Account [cite: 125, 250]
}

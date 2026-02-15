using System;
using BetTax.Shared.Core.Entities;

namespace BetTax.Modules.Reporting.Core.Entities;

public class DailyStateSummary : BaseEntity
{
    public string StateCode { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    // Aggregated Data
    public decimal TotalGrossWinnings { get; set; }
    public decimal TotalTaxCollected { get; set; }
    public int TransactionCount { get; set; }

    // We update this daily or per-transaction via an Integration Event
    public void UpdateTotals(decimal gross, decimal tax)
    {
        TotalGrossWinnings += gross;
        TotalTaxCollected += tax;
        TransactionCount++;
    }
}

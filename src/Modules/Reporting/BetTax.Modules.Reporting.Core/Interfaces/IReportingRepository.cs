using System;
using BetTax.Modules.Reporting.Core.Entities;

namespace BetTax.Modules.Reporting.Core.Interfaces;

public interface IReportingRepository
{
    Task<DailyStateSummary> GetSummaryAsync(string stateCode, DateTime date);
    Task SaveSummaryAsync(DailyStateSummary summary);
    Task<List<DailyStateSummary>> GetStateHistoryAsync(string stateCode, DateTime start, DateTime end);
}

using System;
using BetTax.Modules.Reporting.Core.Entities;
using BetTax.Modules.Reporting.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BetTax.Modules.Reporting.Infrastructure.Persistence;


public class ReportingRepository : IReportingRepository
{
    private readonly ReportingDbContext _context;

    public ReportingRepository(ReportingDbContext context) => _context = context;

    public async Task<DailyStateSummary> GetSummaryAsync(string stateCode, DateTime date)
    {
        var summary = await _context.DailyStateSummaries
            .FirstOrDefaultAsync(s => s.StateCode == stateCode && s.Date == date.Date);

        if (summary == null)
        {
            summary = new DailyStateSummary { StateCode = stateCode, Date = date.Date };
            _context.DailyStateSummaries.Add(summary);
        }

        return summary;
    }

    public async Task SaveSummaryAsync(DailyStateSummary summary)
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<DailyStateSummary>> GetStateHistoryAsync(string stateCode, DateTime start, DateTime end)
    {
        return await _context.DailyStateSummaries
            .Where(s => s.StateCode == stateCode && s.Date >= start && s.Date <= end)
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }
}

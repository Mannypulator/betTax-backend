using System;
using BetTax.Modules.Taxation.Core.Entities;
using BetTax.Modules.Taxation.Core.interfaces;

namespace BetTax.Modules.Taxation.Infrastructure.Persistence;

public class TaxLogRepository : ITaxLogRepository
{
    private readonly TaxationDbContext _context;

    public TaxLogRepository(TaxationDbContext context)
    {
        _context = context;
    }

    public async Task AddLogAsync(TaxLog log, CancellationToken ct = default)
    {
        _context.TaxLogs.Add(log);
        await _context.SaveChangesAsync(ct);
    }
}
using System;
using BetTax.Modules.Taxation.Core.Entities;

namespace BetTax.Modules.Taxation.Core.interfaces;

public interface ITaxLogRepository
{
    // The Core only cares that the log is saved, not how EF Core does it
    Task AddLogAsync(TaxLog log, CancellationToken ct = default);
}

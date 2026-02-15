using System;
using BetTax.Modules.Reporting.Core.Entities;
using BetTax.Shared.Infrastructure.MultiTenancy;
using BetTax.Shared.Infrastructure.Persistence;
using Finbuckle.MultiTenant.Abstractions;
using Finbuckle.MultiTenant.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BetTax.Modules.Reporting.Infrastructure.Persistence;

public class ReportingDbContext : BaseDbContext
{
    public ReportingDbContext(
        IMultiTenantContextAccessor<PlatformTenantInfo> accessor,
        DbContextOptions<ReportingDbContext> options) : base(accessor, options) { }

    public DbSet<DailyStateSummary> DailyStateSummaries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("reporting"); // Logical separation

        modelBuilder.Entity<DailyStateSummary>(b =>
        {
            b.IsMultiTenant();
            // Composite index for lightning-fast dashboard lookups
            b.HasIndex(e => new { e.StateCode, e.Date });
        });
    }
}

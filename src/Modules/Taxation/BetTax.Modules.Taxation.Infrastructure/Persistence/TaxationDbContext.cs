using System;
using BetTax.Modules.Taxation.Core.Entities;
using BetTax.Shared.Infrastructure.MultiTenancy;
using BetTax.Shared.Infrastructure.Persistence;
using Finbuckle.MultiTenant.Abstractions;
using Finbuckle.MultiTenant.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BetTax.Modules.Taxation.Infrastructure.Persistence;

public class TaxationDbContext : BaseDbContext
{
    public TaxationDbContext(
        IMultiTenantContextAccessor<PlatformTenantInfo> accessor,
        DbContextOptions<TaxationDbContext> options) : base(accessor, options) { }

    public DbSet<TaxLog> TaxLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("taxation"); // Isolate tables in a schema

        modelBuilder.Entity<TaxLog>(b =>
        {
            b.IsMultiTenant();
            b.HasIndex(e => e.PlatformReference).IsUnique(); // Prevent double-logging
            b.HasIndex(e => e.StateCode); // Optimized for State Dashboards
        });
    }
}

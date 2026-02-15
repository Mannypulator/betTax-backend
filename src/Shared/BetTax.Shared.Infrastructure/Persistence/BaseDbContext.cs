using System;
using BetTax.Shared.Core.Entities;
using Finbuckle.MultiTenant.Abstractions;
using Finbuckle.MultiTenant.EntityFrameworkCore;
using Finbuckle.MultiTenant.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BetTax.Shared.Infrastructure.Persistence;

public abstract class BaseDbContext(IMultiTenantContextAccessor multiTenantContextAccessor, DbContextOptions options) : MultiTenantDbContext(multiTenantContextAccessor, options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Auto-configure all entities inheriting from BaseEntity to be Multi-Tenant
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).IsMultiTenant();
            }
        }
    }
}

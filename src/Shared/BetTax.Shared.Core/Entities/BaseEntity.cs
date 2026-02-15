using System;

namespace BetTax.Shared.Core.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TenantId { get; set; } = string.Empty; // Holds the Platform Identifier (e.g., "bet9ja")
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

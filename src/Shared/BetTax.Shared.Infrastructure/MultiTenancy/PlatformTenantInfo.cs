using System;
using Finbuckle.MultiTenant.Abstractions;

namespace BetTax.Shared.Infrastructure.MultiTenancy;

public record PlatformTenantInfo(string Id, string Identifier, string? Name = null) : TenantInfo(Id, Identifier, Name)
{
    public string? Id { get; set; } // e.g., "GUID-123"
    public string? Identifier { get; set; } // e.g., "bet9ja"
    public string? Name { get; set; } // "Bet9ja Limited"

    // Platform-specific settings
    public string? ApiKey { get; set; }
    public string? WebhookUrl { get; set; }
}

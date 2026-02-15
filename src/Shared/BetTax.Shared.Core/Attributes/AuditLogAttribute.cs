using System;
using BetTax.Shared.Core.Entities;

namespace BetTax.Shared.Core.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class AuditLogAttribute : Attribute
{
    public string RegulationSource { get; }
    public AuditLogAttribute(string source) => RegulationSource = source;
}

// Usage in an Entity (Valid Context)
public class DeductionValidation : BaseEntity
{
    [AuditLog("JTB Guidelines 2024, Regulation 13")] // [cite: 73]
    public decimal NetWinnings { get; set; }
}

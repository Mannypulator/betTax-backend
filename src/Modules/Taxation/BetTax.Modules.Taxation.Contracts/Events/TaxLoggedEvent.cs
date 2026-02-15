using System;
using MediatR;

namespace BetTax.Modules.Taxation.Contracts.Events;



/// <summary>
/// This event is published whenever a tax deduction is successfully logged.
/// Other modules (like Reporting) listen to this to update their dashboards.
/// </summary>
public record TaxLoggedEvent(
    string PlatformReference,
    string StateCode,
    decimal GrossAmount,
    decimal TaxAmount,
    DateTime OccurredAt) : INotification;

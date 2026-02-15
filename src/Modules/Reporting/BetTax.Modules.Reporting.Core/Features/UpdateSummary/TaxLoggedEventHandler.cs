using System;
using BetTax.Modules.Reporting.Core.Entities;
using BetTax.Modules.Reporting.Core.Interfaces;
using BetTax.Modules.Taxation.Contracts.Events;
using MediatR;

namespace BetTax.Modules.Reporting.Core.Features.UpdateSummary;


public class TaxLoggedEventHandler : INotificationHandler<TaxLoggedEvent>
{
    private readonly IReportingRepository _repository;

    public TaxLoggedEventHandler(IReportingRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(TaxLoggedEvent notification, CancellationToken ct)
    {
        // When a tax is logged in the Taxation module, we automatically
        // update our DailyStateSummary here.
        var summary = await _repository.GetSummaryAsync(notification.StateCode, notification.OccurredAt.Date);

        summary.UpdateTotals(notification.GrossAmount, notification.TaxAmount);

        await _repository.SaveSummaryAsync(summary);
    }
}
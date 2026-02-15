using System;
using BetTax.Modules.Taxation.Contracts.Events;
using BetTax.Modules.Taxation.Core.Entities;
using BetTax.Modules.Taxation.Core.interfaces;
using MediatR;

namespace BetTax.Modules.Taxation.Core.Features.LogTax;

// src/Modules/Taxation/BetTax.Modules.Taxation.Core/Features/LogTax/LogTaxCommand.cs
public record LogTaxCommand(
    string PlayerId,
    string StateCode,
    decimal GrossWinnings,
    decimal TaxAmount,
    string PlatformReference) : IRequest<string>;


public class LogTaxHandler : IRequestHandler<LogTaxCommand, string>
{
    private readonly ITaxLogRepository _repository;
    private readonly IMediator _mediator;

    public LogTaxHandler(ITaxLogRepository repository, IMediator mediator)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<string> Handle(LogTaxCommand request, CancellationToken ct)
    {
        var receipt = $"BTX-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        var log = new TaxLog
        {
            PlayerId = request.PlayerId,
            StateCode = request.StateCode,
            GrossWinnings = request.GrossWinnings,
            TaxAmount = request.TaxAmount,
            PlatformReference = request.PlatformReference,
            ReceiptNumber = receipt
        };

        // We call the interface. We don't know this is going to Postgres.
        await _repository.AddLogAsync(log, ct);

        await _mediator.Publish(new TaxLoggedEvent(
            log.PlatformReference,
            log.StateCode,
            log.GrossWinnings,
            log.TaxAmount,
            log.CreatedAt), ct);

        return receipt;
    }
}

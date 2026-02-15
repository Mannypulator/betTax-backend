using System;
using BetTax.Modules.Payments.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace BetTax.Modules.Payments.Infrastructure.Services;

public class PaymentOrchestrator
{
    private readonly IEnumerable<IPaymentProvider> _providers;
    private readonly ILogger<PaymentOrchestrator> _logger;

    public PaymentOrchestrator(IEnumerable<IPaymentProvider> providers, ILogger<PaymentOrchestrator> logger)
    {
        _providers = providers;
        _logger = logger;
    }

    public async Task ProcessSettlementAsync(decimal totalAmount, string stateAccount)
    {
        decimal stateShare = totalAmount * 0.80m;
        decimal appShare = totalAmount * 0.20m;

        // Try Paystack first, then Flutterwave
        foreach (var provider in _providers.OrderBy(p => p.ProviderName == "Paystack" ? 0 : 1))
        {
            try
            {
                _logger.LogInformation("Attempting settlement via {Provider}", provider.ProviderName);
                var reference = await provider.InitiateSplitPaymentAsync(totalAmount, stateAccount, stateShare, appShare);
                _logger.LogInformation("Settlement successful: {Ref}", reference);
                return; // Success! Exit the loop.
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Provider {Provider} failed. Error: {Msg}", provider.ProviderName, ex.Message);
                continue; // Try the next provider in the list (Failover)
            }
        }

        throw new Exception("All payment gateways are currently unavailable.");
    }
}

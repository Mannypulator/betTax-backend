using System;
using System.Net.Http.Json;
using BetTax.Modules.Payments.Core.Interfaces;

namespace BetTax.Modules.Payments.Infrastructure.Providers;

// src/Modules/Payments/BetTax.Modules.Payments.Infrastructure/Providers/FlutterwaveProvider.cs
public class FlutterwaveProvider : IPaymentProvider
{
    private readonly HttpClient _httpClient;
    public string ProviderName => "Flutterwave";

    public FlutterwaveProvider(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<string> InitiateSplitPaymentAsync(decimal totalAmount, string stateAccount, decimal stateShare, decimal appShare)
    {
        var payload = new
        {
            amount = totalAmount, // Flutterwave accepts decimals/naira
            currency = "NGN",
            tx_ref = $"BTX-{Guid.NewGuid()}",
            subaccounts = new[]
            {
                new {
                    id = stateAccount, // Flutterwave Subaccount ID
                    transaction_charge_type = "flat",
                    transaction_charge = stateShare
                }
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.ravepay.co/v3/payments", payload);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<dynamic>();
        return result?.data?.tx_ref?.ToString() ?? throw new Exception("Flutterwave Ref Missing");
    }
}

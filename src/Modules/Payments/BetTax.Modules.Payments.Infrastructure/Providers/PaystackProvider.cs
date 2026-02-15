
using BetTax.Modules.Payments.Core.Interfaces;
using System.Net.Http.Json;

namespace BetTax.Modules.Payments.Infrastructure.Providers;


public class PaystackProvider : IPaymentProvider
{
    private readonly HttpClient _httpClient;
    public string ProviderName => "Paystack";

    public PaystackProvider(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<string> InitiateSplitPaymentAsync(decimal totalAmount, string stateAccount, decimal stateShare, decimal appShare)
    {
        // Paystack works in KOBO (multiply by 100)
        var payload = new
        {
            amount = (int)(totalAmount * 100),
            email = "settlement@bettax.com",
            subaccount = stateAccount, // The State's Subaccount code
            transaction_charge = (int)(appShare * 100), // BetTax's 20% cut
            bearer = "subaccount" // The state pays the gateway fee
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.paystack.co/transaction/initialize", payload);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<dynamic>();
        return result?.data?.reference?.ToString() ?? throw new Exception("Paystack Ref Missing");
    }
}

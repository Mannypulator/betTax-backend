using System;
using BetTax.Modules.Payments.Core.Interfaces;
using BetTax.Modules.Payments.Infrastructure.Providers;
using BetTax.Modules.Payments.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BetTax.Modules.Payments.Infrastructure;

public static class PaymentsModule
{
    public static IServiceCollection AddPaymentsModule(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient<IPaymentProvider, PaystackProvider>(client =>
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config["Paystack:SecretKey"]}");
        });

        services.AddHttpClient<IPaymentProvider, FlutterwaveProvider>(client =>
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config["Flutterwave:SecretKey"]}");
        });

        services.AddScoped<PaymentOrchestrator>();

        return services;
    }
}

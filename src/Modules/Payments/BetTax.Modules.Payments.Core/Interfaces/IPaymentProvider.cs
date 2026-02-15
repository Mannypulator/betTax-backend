using System;

namespace BetTax.Modules.Payments.Core.Interfaces;

public interface IPaymentProvider
{
    string ProviderName { get; }
    Task<string> InitiateSplitPaymentAsync(decimal totalAmount, string stateAccount, decimal stateShare, decimal appShare);
}

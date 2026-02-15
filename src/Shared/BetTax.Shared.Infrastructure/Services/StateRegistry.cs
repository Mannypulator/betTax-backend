// src/Shared/BetTax.Shared.Infrastructure/Services/StateRegistry.cs
using Microsoft.Extensions.Caching.Memory;
using BetTax.Shared.Core.Entities;

namespace BetTax.Shared.Infrastructure.Services;

public interface IStateRegistry
{
    Task<StateLookup?> GetStateByCodeAsync(string code);
}

public class StateRegistry : IStateRegistry
{
    private readonly IMemoryCache _cache;
    private const string CacheKey = "NigerianStates";

    public StateRegistry(IMemoryCache cache) => _cache = cache;

    public async Task<StateLookup?> GetStateByCodeAsync(string code)
    {
        var states = await _cache.GetOrCreateAsync(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24);
            return Task.FromResult(new List<StateLookup>
            {
                new StateLookup { Code = "LA", Name = "Lagos", ResidentRate = 0.05m, NonResidentRate = 0.15m },
                new StateLookup { Code = "KN", Name = "Kano", ResidentRate = 0.05m, NonResidentRate = 0.15m },
                new StateLookup { Code = "FCT", Name = "Abuja", ResidentRate = 0.05m, NonResidentRate = 0.15m }
            });
        });

        return states?.FirstOrDefault(s => s.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
    }
}
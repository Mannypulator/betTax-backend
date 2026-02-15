using System;
using Microsoft.AspNetCore.Routing;

namespace BetTax.Shared.Infrastructure.Slices;

public interface ISlice
{
    void AddEndpoint(IEndpointRouteBuilder endpointRouteBuilder);
}

using System;
using BetTax.Modules.Taxation.Core.Features.LogTax;
using BetTax.Modules.Taxation.Core.interfaces;
using BetTax.Modules.Taxation.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BetTax.Modules.Taxation.Infrastructure;

public static class TaxationModule
{
    public static IServiceCollection AddTaxationModule(this IServiceCollection services, IConfiguration config)
    {
        // 1. Add DbContext
        services.AddDbContext<TaxationDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // 2. Register the Interface -> Implementation mapping
        services.AddScoped<ITaxLogRepository, TaxLogRepository>();

        return services;
    }
    public static IEndpointRouteBuilder MapTaxationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/tax/log", async (LogTaxCommand command, IMediator mediator) =>
        {
            var receipt = await mediator.Send(command);
            return Results.Ok(new { ReceiptNumber = receipt, Status = "Logged" });
        })
        .RequireAuthorization("PlatformHandshake"); // Uses our TenantAuthHandler

        return app;
    }
}

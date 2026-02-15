using System;
using BetTax.Modules.Reporting.Core.Interfaces;
using BetTax.Modules.Reporting.Infrastructure.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BetTax.Modules.Reporting.Infrastructure;
public static class ReportingModule
{
    public static IServiceCollection AddReportingModule(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<ReportingDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<IReportingRepository, ReportingRepository>();

        return services;
    }

    public static IEndpointRouteBuilder MapReportingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/reporting/state/{stateCode}", async (string stateCode, IReportingRepository repo) =>
        {
            var history = await repo.GetStateHistoryAsync(stateCode, DateTime.UtcNow.AddDays(-30), DateTime.UtcNow);
            return Results.Ok(history);
        })
        .RequireAuthorization("PlatformHandshake");

        return app;
    }
}

// src/Shared/BetTax.Shared.Infrastructure/Security/TenantAuthHandler.cs
using Finbuckle.MultiTenant.Abstractions;
using BetTax.Shared.Infrastructure.MultiTenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace BetTax.Shared.Infrastructure.Security;

public class TenantApiKeyRequirement : IAuthorizationRequirement { }

public class TenantAuthHandler : AuthorizationHandler<TenantApiKeyRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IMultiTenantContextAccessor<PlatformTenantInfo> _tenantAccessor;

    public TenantAuthHandler(
        IHttpContextAccessor httpContextAccessor,
        IMultiTenantContextAccessor<PlatformTenantInfo> tenantAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        _tenantAccessor = tenantAccessor;
    }

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, TenantApiKeyRequirement requirement)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Task.CompletedTask;

        // 1. Get the current resolved tenant (The Betting Platform)
        var currentPlatform = _tenantAccessor.MultiTenantContext?.TenantInfo;

        if (currentPlatform == null)
        {
            return Task.CompletedTask; // Finbuckle failed to resolve tenant from header
        }

        // 2. Extract the API Key from the request header [cite: 143]
        if (!httpContext.Request.Headers.TryGetValue("X-Api-Key", out var providedApiKey))
        {
            return Task.CompletedTask; // Missing API Key
        }

        // 3. Securely compare the provided key with the stored key [cite: 221]
        // In production, use constant-time comparison to prevent timing attacks
        if (currentPlatform.ApiKey == providedApiKey.ToString())
        {
            context.Succeed(requirement); // Handshake Authorized! [cite: 119]
        }

        return Task.CompletedTask;
    }
}
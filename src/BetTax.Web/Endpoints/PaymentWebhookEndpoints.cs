using System;
using System.Security.Cryptography;
using System.Text;
using MediatR;

namespace BetTax.Web.Endpoints;

// src/BetTax.Api/Endpoints/PaymentWebhookEndpoints.cs
public static class PaymentWebhookEndpoints
{
    public static void MapPaymentWebhooks(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/payments/webhooks");

        // Paystack Webhook
        group.MapPost("/paystack", async (
            HttpRequest request,
            IMediator mediator,
            IConfiguration config) =>
        {
            var secret = config["Paystack:SecretKey"];
            var signature = request.Headers["x-paystack-signature"].ToString();

            using var reader = new StreamReader(request.Body);
            var body = await reader.ReadToEndAsync();

            if (!VerifyPaystackSignature(body, signature, secret))
                return Results.BadRequest("Invalid Signature");

            // Dispatch to Payments Module via MediatR
            await mediator.Publish(new PaymentWebhookReceived(body, "Paystack"));

            return Results.Ok();
        });

        // Flutterwave Webhook
        group.MapPost("/flutterwave", async (
            HttpRequest request,
            IMediator mediator,
            IConfiguration config) =>
        {
            var secret = config["Flutterwave:SecretHash"]; // Flutterwave uses a custom hash
            var signature = request.Headers["verif-hash"].ToString();

            if (signature != secret) return Results.BadRequest("Invalid Hash");

            using var reader = new StreamReader(request.Body);
            var body = await reader.ReadToEndAsync();

            await mediator.Publish(new PaymentWebhookReceived(body, "Flutterwave"));

            return Results.Ok();
        });
    }

    private static bool VerifyPaystackSignature(string body, string signature, string secret)
    {
        var keyByte = Encoding.UTF8.GetBytes(secret);
        using var hmac = new HMACSHA512(keyByte);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
        var hashString = BitConverter.ToString(hash).Replace("-", "").ToLower();
        return hashString == signature;
    }
}

using System.Net.Http.Json;
using System.Text.Json;
using DomainLayer.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InfrastructureLayer.Payments;

public sealed class ZarinPalGateway(HttpClient client, IConfiguration config, ILogger<ZarinPalGateway> logger) : IPaymentGateway
{
    private readonly string? merchant = config["Payment:MerchantId"];
    private const string Host = "https://payment.zarinpal.com";

    private async Task<JsonElement?> Send(string action, object payload, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(merchant)) return null;
        try
        {
            using var response = await client.PostAsJsonAsync($"{Host}/pg/v4/payment/{action}.json", payload, token);
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadFromJsonAsync<JsonElement>(token);
            if (json.ValueKind == JsonValueKind.Object && json.TryGetProperty("data", out var data)
                && data.ValueKind == JsonValueKind.Object) return data;
        }
        catch (Exception error) when (error is HttpRequestException or JsonException or TaskCanceledException)
        {
            logger.LogWarning("Payment provider unavailable for {Action}", action);
        }
        return null;
    }

    public async Task<PaymentRequestResult> Request(long amount, string callbackUrl, string description, CancellationToken token)
    {
        var result = await Send("request", new
        {
            merchant_id = merchant, amount = checked(amount * 10), currency = "IRR", callback_url = callbackUrl, description
        }, token);
        if (result is not { } data || !data.TryGetProperty("code", out var code) || code.ToString() != "100"
            || !data.TryGetProperty("authority", out var field) || field.GetString() is not { Length: > 0 } authority)
            return new(false);
        return new(true, authority, $"{Host}/pg/StartPay/{Uri.EscapeDataString(authority)}");
    }

    public async Task<PaymentVerifyResult> Verify(long amount, string authority, CancellationToken token)
    {
        var result = await Send("verify", new { merchant_id = merchant, amount = checked(amount * 10), authority }, token);
        if (result is not { } data || !data.TryGetProperty("code", out var code)) return new(PaymentVerifyStatus.Unavailable);
        if (code.ToString() is "100" or "101" && data.TryGetProperty("ref_id", out var reference)
            && !string.IsNullOrWhiteSpace(reference.ToString())) return new(PaymentVerifyStatus.Paid, reference.ToString());
        return new(PaymentVerifyStatus.NotPaid);
    }
}

using DomainLayer.Interfaces;

namespace InfrastructureLayer.Payments;

public sealed class DevelopmentGateway : IPaymentGateway
{
    public Task<PaymentRequestResult> Request(long amount, string callbackUrl, string description, CancellationToken token)
    {
        var authority = "dev-" + Guid.NewGuid().ToString("N");
        return Task.FromResult(new PaymentRequestResult(true, authority, "/payment/demo/" + callbackUrl.Split('/').Last()));
    }

    public Task<PaymentVerifyResult> Verify(long amount, string authority, CancellationToken token) =>
        Task.FromResult(authority.StartsWith("dev-", StringComparison.Ordinal)
            ? new PaymentVerifyResult(PaymentVerifyStatus.Paid, authority)
            : new PaymentVerifyResult(PaymentVerifyStatus.NotPaid));
}

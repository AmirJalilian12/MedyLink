namespace DomainLayer.Interfaces
{
    public interface ISmsSender
    {
        Task<bool> SendVerifyCode(string phoneNumber, string code, CancellationToken cancellationToken);
    }

    public interface IPaymentGateway
    {
        /// <param name="amount">تومان</param>
        Task<PaymentRequestResult> Request(long amount, string callbackUrl, string description, CancellationToken cancellationToken);
        Task<PaymentVerifyResult> Verify(long amount, string authority, CancellationToken cancellationToken);
    }

    public record PaymentRequestResult(bool Success, string? Authority = null, string? RedirectUrl = null);

    public record PaymentVerifyResult(PaymentVerifyStatus Status, string? RefId = null);

    public enum PaymentVerifyStatus { Paid, NotPaid, Unavailable }
}

using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Subscriptions;
using InfrastructureLayer.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedyLink.Controllers;

[Authorize]
public sealed class PaymentController(SubscriptionService service, ISubscriptionRepository repository,
    OrderService payments, IOrderRepository orders, IPaymentGateway gateway, SiteSettings site) : SiteBaseController
{
    [HttpGet("/panel/subscription")]
    public async Task<IActionResult> Index()
    {
        return View(new UserSubscriptionViewModel
        {
            IsDemo = gateway is DevelopmentGateway,
            ActiveUntil = await repository.GetActiveUntil(UserId, Token),
            Orders = await orders.GetUserOrders(UserId, Token), Plans = await service.Plans(Token)
        });
    }

    [HttpPost("/payment/buy/{id:long}")]
    public async Task<IActionResult> Buy(long id)
    {
        if (gateway is not DevelopmentGateway && !site.PaymentsConfigured)
        {
            Notify("درگاه پرداخت هنوز تنظیم نشده است.", false);
            return RedirectToAction(nameof(Index));
        }
        var payment = await payments.Start(UserId, id, site.Origin, Token);
        if (payment.Success) return Redirect(payment.RedirectUrl!);
        Notify("شروع پرداخت ممکن نشد. دوباره تلاش کنید.", false);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/payment/demo/{id:long}")]
    public async Task<IActionResult> Demo(long id)
    {
        if (gateway is not DevelopmentGateway) return NotFound();
        var order = await orders.GetOrder(id, Token);
        if (order == null || order.UserId != UserId || order.Status != OrderStatus.Pending) return NotFound();
        return View(new OrderViewModel { Id = id, TrackingCode = order.TrackingCode, Amount = order.Detail.Amount, PlanTitle = order.Detail.PlanTitle });
    }

    [HttpPost("/payment/demo/{id:long}")]
    public async Task<IActionResult> Confirm(long id, bool approve)
    {
        if (gateway is not DevelopmentGateway) return NotFound();
        var order = await orders.GetOrder(id, Token);
        if (order == null || order.UserId != UserId || order.Status != OrderStatus.Pending) return NotFound();
        if (approve) return Finish(await payments.Verify(id, order.Authority, Token));
        order.Status = OrderStatus.Canceled;
        await orders.TrySaveChanges(Token);
        return Finish(VerifyPaymentResult.Canceled);
    }

    [AllowAnonymous, HttpGet("/payment/return/{id:long}")]
    public async Task<IActionResult> Callback(long id, string? authority, string? status)
    {
        if (gateway is DevelopmentGateway) return NotFound();
        return Finish(status == "OK" ? await payments.Verify(id, authority, Token) : VerifyPaymentResult.Canceled);
    }

    [HttpPost("/payment/check/{id:long}")]
    public async Task<IActionResult> Check(long id)
    {
        if (gateway is DevelopmentGateway) return NotFound();
        var order = await orders.GetOrder(id, Token);
        if (order?.UserId != UserId) return NotFound();
        return Finish(await payments.Verify(id, order.Authority, Token));
    }

    private IActionResult Finish(VerifyPaymentResult result)
    {
        var paid = result is VerifyPaymentResult.Success or VerifyPaymentResult.AlreadyPaid;
        Notify(result switch
        {
            VerifyPaymentResult.Success => "پرداخت تأیید و اشتراک فعال شد.",
            VerifyPaymentResult.AlreadyPaid => "اشتراک این سفارش قبلاً فعال شده است.",
            VerifyPaymentResult.Canceled => "پرداخت لغو شد.",
            _ => "پرداخت تأیید نشد. در صورت کسر وجه، وضعیت سفارش را دوباره بررسی کنید."
        }, paid);
        return RedirectToAction(nameof(Index));
    }
}

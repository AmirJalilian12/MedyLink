using DomainLayer.Interfaces;
using DomainLayer.Models.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedyLink.Controllers;

[Authorize]
public sealed class OrderController(IOrderRepository orders) : SiteBaseController
{
    [HttpGet("/panel/orders/detail")]
    public async Task<IActionResult> Detail(string? trackingCode)
    {
        if (!string.IsNullOrWhiteSpace(trackingCode))
        {
            var order = await orders.Find(trackingCode.Trim().ToUpperInvariant(),
                User.IsInRole(RoleNames.Admin) ? null : UserId, Token);
            if (order != null) return View(order);
        }

        Notify("سفارشی با این کد پیگیری پیدا نشد.", false);
        return RedirectToAction("Index", "Payment");
    }
}

using ApplicationLayer.Services;
using DomainLayer.ViewModels.Subscriptions;
using Microsoft.AspNetCore.Mvc;

namespace MedyLink.Controllers;

public sealed class HomeController(SubscriptionService subscriptions) : SiteBaseController
{
    [HttpGet("/")]
    public async Task<IActionResult> Index() => View(new HomeViewModel { Plans = await subscriptions.Plans(Token) });

    [Route("/error")]
    [IgnoreAntiforgeryToken]
    public IActionResult Error() => View();
}

using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace MedyLink.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public abstract class SiteBaseController : Controller
{
    protected long UserId => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    protected CancellationToken Token => HttpContext.RequestAborted;

    protected void Notify(string message, bool success = true) =>
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
}

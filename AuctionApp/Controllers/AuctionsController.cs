using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuctionApp.Controllers;

[Authorize]
public class AuctionsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
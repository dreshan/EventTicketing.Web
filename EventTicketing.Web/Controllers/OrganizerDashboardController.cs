using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventTicketing.Web.Controllers
{
    public class OrganizerDashboardController : Controller
    {
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.UserId = userId;
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace EventTicketing.Web.Controllers
{
    public class ManageBookingsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ManageBookingsController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}

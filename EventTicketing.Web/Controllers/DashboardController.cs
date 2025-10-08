using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventTicketing.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> DashBoardCards()
        {
            var availableEvents = await _context.Event
                .Where(e => e.IsPublished && e.EventDate >= DateTime.Today)
                .Include(e => e.TicketTypes)
                .OrderBy(e => e.EventDate)
                .Take(10)
                .ToListAsync();

            return View(availableEvents);
        }

        public async Task<IActionResult> Index()
        {
            var availableEvents = await _context.Event
                .Where(e => e.IsPublished && e.EventDate >= DateTime.Today)
                .Include(e => e.TicketTypes)
                .OrderBy(e => e.EventDate)
                .Take(10)
                .ToListAsync();

            return View(availableEvents);
        }
    }
}

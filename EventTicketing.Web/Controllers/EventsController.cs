using EventTicketing.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventTicketing.Web.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Events
        public async Task<IActionResult> Index(string SearchTerm, string Category)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var categories = new List<string>
            {
                "Music", "Sports", "Arts & Theatre", "Food & Drink",
                "Business", "Cultural", "Other"
            };

            ViewBag.CategoryList = new SelectList(categories, Category);
            ViewBag.CurrentSearch = SearchTerm;

            IQueryable<Event> query = _context.Event.Where(e => e.OrganizerId.ToString() == userId);

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                query = query.Where(e => e.Title.Contains(SearchTerm) || e.Location.Contains(SearchTerm));
            }

            if (!string.IsNullOrEmpty(Category))
            {
                query = query.Where(e => e.Category == Category);
            }

            var events = await query.OrderByDescending(e => e.EventDate).ToListAsync();
            return View(events);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.Id == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        public IActionResult Create()
        {
            // 1. Fetch Organizers from DB
            var organizers = _context.Users
                .Where(u => u.Role == "Organizer")
                .OrderBy(u => u.LastName)
                .ToList();

            // 2. Define Categories
            var categories = new List<string>
            {
                "Music", "Sports", "Arts & Theatre", "Food & Drink",
                "Business", "Cultural", "Other"
            };

            // 3. Set ViewBag.OrganizerList (Value is ID, Text is FirstName)
            ViewBag.OrganizerList = new SelectList(organizers, "Id", "FirstName");

            // 4. Set ViewBag.CategoryList (Since it's just a list of strings, it's simple)
            ViewBag.CategoryList = new SelectList(categories);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventId,Title,Description,EventDate,Location,Price,AvailableTickets,Category,Organizer,IsActive,IsPublished,OrganizerId")] Event @event)
        {
            if (ModelState.IsValid)
            {
                @event.Id = Guid.NewGuid();
                @event.CreatedAt = DateTime.UtcNow;
                @event.UpdatedAt = DateTime.UtcNow;
                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(@event);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event.FindAsync(id);
            if (@event == null)
            {
                return NotFound();
            }
            return View(@event);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Title,Description,EventDate,Location,Price,AvailableTickets,Category,Organizer,IsActive,IsPublished,OrganizerId")] Event @event)
        {
            if (id != @event.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                @event.UpdatedAt = DateTime.UtcNow;
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(@event);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.Id == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var @event = await _context.Event.FindAsync(id);

            if (@event == null)
            {
                return NotFound();
            }

            bool hasOrders = await _context.Orders
                .AnyAsync(o => o.Event != null && o.Event.Id == id);

            if (hasOrders)
            {
                TempData["ErrorMessage"] = "Event cannot be deleted because there are existing orders associated with it.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            _context.Event.Remove(@event);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(Guid id)
        {
            return _context.Event.Any(e => e.Id == id);
        }

        [AllowAnonymous]
        public async Task<IActionResult> CustomerSearch(string SearchTerm, string Category, DateTime? Date)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.UserId = userId;

            var categories = new List<string>
                {
                    "Music", "Sports", "Arts & Theatre", "Food & Drink",
                    "Business", "Cultural", "Other"
                };

            ViewBag.CategoryList = new SelectList(categories, Category);

            ViewBag.CurrentSearchTerm = SearchTerm;
            ViewBag.CurrentDate = Date?.ToString("yyyy-MM-dd");

            IQueryable<Event> query = _context.Event
                .Include(e => e.TicketTypes)
                .Where(e => e.IsPublished && e.EventDate >= DateTime.Today);

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                query = query.Where(e => e.Title.Contains(SearchTerm) || e.Location.Contains(SearchTerm));
            }

            if (!string.IsNullOrEmpty(Category))
            {
                query = query.Where(e => e.Category == Category);
            }

            if (Date.HasValue)
            {
                DateTime searchDate = Date.Value.Date;
                query = query.Where(e => e.EventDate.Date == searchDate);
            }

            var events = await query.OrderBy(e => e.EventDate).ToListAsync();
            return View(events);
        }

        [HttpGet]
        public async Task<IActionResult> AvailableEvents()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.UserId = userId;

            var currentEvents = await _context.Event
                .Where(e => e.IsPublished && e.EventDate >= DateTime.Today)
                .OrderBy(e => e.CreatedAt)
                .ToListAsync();

            return View(currentEvents);
        }

        [HttpGet]
        public async Task<IActionResult> EventDetails(Guid id, string userId)
        {
            var eventItem = await _context.Event.FindAsync(id);
            if (!int.TryParse(userId, out int userIdInt))
            {
                return BadRequest("Invalid user ID");
            }

            var user = await _context.Users.FindAsync(userIdInt);

            if (eventItem == null || !eventItem.IsPublished)
            {
                return NotFound();
            }

            var viewModel = new EventDetailsViewModel
            {
                Event = eventItem,
                Quantity = eventItem.AvailableTickets,
                TicketPrice = eventItem.Price,
                CustomerID = user != null ? user.Id : 0
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ConfirmBooking(EventDetailsViewModel model)
        {
            model.Event = await _context.Event.FindAsync(model.Event.Id);

            if (model.Event == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View("Details", model);
            }

            var customerIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (customerIdClaim == null || !int.TryParse(customerIdClaim, out int customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var totalAmount = model.Quantity * model.TicketPrice;

            var newOrder = new Order
            {
                CustomerID = customerId,
                TotalAmount = totalAmount,
                PaymentStatus = "Pending",
                OrderDate = DateTime.UtcNow,
                TicketCount = model.Quantity,
                Event = model.Event
            };


            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            var confirmationModel = new BookingConfirmationViewModel
            {
                Order = newOrder,
                EventTitle = model.Event.Title,
                Quantity = model.Quantity
            };

            return View(confirmationModel);
        }


    }
}

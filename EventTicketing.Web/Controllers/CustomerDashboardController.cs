using EventTicketing.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System.Security.Claims;

namespace EventTicketing.Web.Controllers
{
    public class CustomerDashboardController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CustomerDashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.UserId = userId;
            return View();
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.UserId = userId;

            // Convert userId to int for comparison with CustomerID
            if (!int.TryParse(userId, out int customerId))
            {
                // Handle error, e.g., return an error view or empty list
                return View(new List<OrderWithEventViewModel>());
            }

            var bookings = await _db.Orders
                .AsNoTracking()
                .Include(o => o.Event) // include related event details
                .Where(o => o.CustomerID == customerId)
                .Select(o => new OrderWithEventViewModel
                {
                    OrderId = o.OrderID,
                    OrderDate = o.OrderDate,
                    Status = o.PaymentStatus,
                    EventId = o.Event != null ? o.Event.Id : Guid.Empty,
                    EventName = o.Event != null ? o.Event.Title : null,
                    EventDate = o.Event != null ? o.Event.EventDate : (DateTime?)null,
                    Venue = o.Event != null ? o.Event.Location : null,
                    Quantity = o.TicketCount,
                    TotalPrice = o.TotalAmount,
                    AvailableTickets = o.Event != null ? o.Event.AvailableTickets : 0,
                    UnitPrice = o.TicketCount > 0 ? o.TotalAmount / o.TicketCount : 0
                })
                .ToListAsync();

            return View("~/Views/ManageBookings/Index.cshtml", bookings);
        }

        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var order = await _db.Orders
                .Include(o => o.Event)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out var userId))
            {
                TempData["Error"] = "Unauthorized access.";
                return RedirectToAction("MyBookings");
            }

            if (order == null || order.CustomerID != userId)
            {
                TempData["Error"] = "Order not found or unauthorized access.";
                return RedirectToAction("MyBookings");
            }

            if (string.Equals(order.PaymentStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Info"] = "This order is already cancelled.";
                return RedirectToAction("MyBookings");
            }

            if (order.Event != null)
            {
                order.Event.AvailableTickets += order.TicketCount;

                order.PaymentStatus = "Cancelled";

                await _db.SaveChangesAsync();

                TempData["Success"] = $"Order #{order.OrderID} cancelled. {order.TicketCount} tickets have been released back to stock.";
            }
            else
            {
                TempData["Error"] = "Could not find the associated event to release tickets.";
            }


            var bookings = await _db.Orders
                .AsNoTracking()
                .Include(o => o.Event) // include related event details
                .Where(o => o.CustomerID == userId)
                .Select(o => new OrderWithEventViewModel
                {
                    OrderId = o.OrderID,
                    OrderDate = o.OrderDate,
                    Status = o.PaymentStatus,
                    EventId = o.Event != null ? o.Event.Id : Guid.Empty,
                    EventName = o.Event != null ? o.Event.Title : null,
                    EventDate = o.Event != null ? o.Event.EventDate : (DateTime?)null,
                    Venue = o.Event != null ? o.Event.Location : null,
                    Quantity = o.TicketCount,
                    TotalPrice = o.TotalAmount,
                    AvailableTickets = o.Event != null ? o.Event.AvailableTickets : 0,
                    UnitPrice = o.TicketCount > 0 ? o.TotalAmount / o.TicketCount : 0
                })
                .ToListAsync();

            return View("~/Views/ManageBookings/Index.cshtml", bookings);
        }

    }
}

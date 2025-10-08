using EventTicketing.Web.Models;
using EventTicketing.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;

namespace EventTicketing.Web.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly TicketService _ticketService;

        public CheckoutController(ApplicationDbContext dbContext, TicketService ticketService)
        {
            _dbContext = dbContext;
            _ticketService = ticketService; 
        }
        [HttpGet]

        public IActionResult Index(int orderId)
        {
            var order = _dbContext.Orders.Find(orderId);
            if (order == null || order.PaymentStatus != "Pending")
            {
                return NotFound();
            }

            return View(order);
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult DummyPayment(int orderId)
        {
            var order = _dbContext.Orders.Find(orderId);
            if (order == null || order.PaymentStatus != "Pending")
            {
                return RedirectToAction("Failure", "Order");
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessDummyPayment(int orderId, bool success)
        {
            var order = await _dbContext.Orders.FindAsync(orderId);

            if (order == null || order.PaymentStatus != "Pending")
            {
                TempData["ErrorMessage"] = "Order is invalid or already processed.";
                return RedirectToAction("Failure", "Order");
            }

            if (success)
            {
                order.PaymentStatus = "Paid";
                order.PaymentTransactionID = $"DUMMY-{Guid.NewGuid().ToString().Substring(0, 8)}";
                order.PaymentMethod = "Dummy Gateway";

                await _dbContext.SaveChangesAsync();

                TempData["SuccessMessage"] = "Payment simulation successful!";
                return RedirectToAction("Confirmation", "Order", new { id = order.OrderID });
            }
            else
            {
                order.PaymentStatus = "Failed";

                await _dbContext.SaveChangesAsync();

                TempData["ErrorMessage"] = "Payment simulation failed. Please try again.";
                return RedirectToAction("Failure", "Order", new { id = order.OrderID });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessTestPayment(PaymentInputModel model)
        {
            var orderToProcess = await _dbContext.Orders.FindAsync(model.OrderId);

            orderToProcess.PaymentStatus = "Paid";
            orderToProcess.PaymentTransactionID = $"TEST-CARD-{Guid.NewGuid().ToString().Substring(0, 8)}";
            orderToProcess.PaymentMethod = "Simulated Card";

            int hardcodedQuantity = model.Quantity;
            Guid hardcodedEventId = model.EventId;
            decimal hardcodedTicketPrice = model.TicketPrice;

            await _ticketService.GenerateTicketsForOrder(
                orderToProcess,
                hardcodedEventId,
                hardcodedQuantity,
                hardcodedTicketPrice);

            await _dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = "Tickets purchased successfully!";
            return RedirectToAction("Receipt", "Order", new { id = orderToProcess.OrderID });
        }

        [HttpGet]
        public async Task<IActionResult> ProcessPayment(int orderId)
        {
            var order = await _dbContext.Orders.FindAsync(orderId);

            if (order == null)
            {
                return NotFound();
            }

            var paymentViewModel = new PaymentDetailsViewModel
            {
                Order = order,
                OrderId = order.OrderID,
                TotalAmount = order.TotalAmount
            };

            return View("ProcessPayment", paymentViewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompletePayment(PaymentDetailsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("CreditCardDetails", model);
            }

            var order = await _dbContext.Orders.FindAsync(model.OrderId);
            if (order == null)
            {
                return NotFound();
            }

            bool paymentSuccess = true;

            if (paymentSuccess)
            {
                order.PaymentStatus = "Paid";
                order.OrderDate = DateTime.UtcNow;
                _dbContext.Orders.Update(order);

                var eTicket = new ETicket
                {
                    OrderID = order.OrderID,
                    EventId = order.Event != null ? order.Event.Id : Guid.Empty,
                    TicketNumber = Guid.NewGuid().ToString("N").Substring(0, 10),
                };
                _dbContext.ETickets.Add(eTicket);


                string qrCodeBase64;
                using (var qrGenerator = new QRCodeGenerator())
                {
                    var qrCodeData = qrGenerator.CreateQrCode(eTicket.TicketNumber, QRCodeGenerator.ECCLevel.Q);
                    var qrCode = new BitmapByteQRCode(qrCodeData);
                    var qrCodeBytes = qrCode.GetGraphic(20); // 20 = pixel per module
                    qrCodeBase64 = Convert.ToBase64String(qrCodeBytes);
                }

                var viewModel = new ConfirmationViewModel
                {
                    Order = order,
                    Ticket = eTicket,
                    QRCodeBase64 = qrCodeBase64
                };

                return View("Confirmation", viewModel);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Payment failed. Please check your card details and try again.");
                return View("CreditCardDetails", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(int orderId)
        {
            var order = await _dbContext.Orders
                                        .Include(o => o.Event)
                                        .Include(o => o.ETickets)
                                        .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order == null || order.PaymentStatus != "Paid")
            {
                return RedirectToAction("Index", "Home"); // Or an error page
            }

            var viewModel = new ConfirmationViewModel
            {
                Order = order
            };

            return View(viewModel);
        }
    }
}

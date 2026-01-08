using EventTicketing.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace EventTicketing.Web.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();
            var totalRevenue = await _context.Orders
                .Where(o => o.PaymentStatus == "Paid")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var recentOrders = await _context.Orders
                .Include(o => o.Event)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            var recentUsers = await _context.Users
                .OrderByDescending(u => u.Id)
                .Take(5)
                .ToListAsync();

            var viewModel = new AdminDashboardViewModel
            {
                TotalUsers = totalUsers,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                RecentOrders = recentOrders,
                RecentUsers = recentUsers
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Reports()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DownloadUserReport()
        {
            var users = await _context.Users.ToListAsync();
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Users");



            worksheet.Cells["A1"].Value = "ID";
            worksheet.Cells["B1"].Value = "Username";
            worksheet.Cells["C1"].Value = "Email";
            worksheet.Cells["D1"].Value = "Role";

            int row = 2;
            foreach (var user in users)
            {
                worksheet.Cells[row, 1].Value = user.Id;
                worksheet.Cells[row, 2].Value = user.Username;
                worksheet.Cells[row, 3].Value = user.Email;
                worksheet.Cells[row, 4].Value = user.Role;
                row++;
            }

            worksheet.Cells["A1:D1"].Style.Font.Bold = true;
            worksheet.Cells.AutoFitColumns();

            var stream = new MemoryStream(package.GetAsByteArray());
            string fileName = $"User_Report_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        public async Task<IActionResult> DownloadSalesReport()
        {
            var orders = await _context.Orders
                .Include(o => o.Event)
                .ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Sales");

            worksheet.Cells["A1"].Value = "Order ID";
            worksheet.Cells["B1"].Value = "Event Name";
            worksheet.Cells["C1"].Value = "Amount";
            worksheet.Cells["D1"].Value = "Payment Status";
            worksheet.Cells["E1"].Value = "Order Date";

            int row = 2;
            foreach (var order in orders)
            {
                worksheet.Cells[row, 1].Value = order.OrderID;
                worksheet.Cells[row, 2].Value = order.Event?.Title;
                worksheet.Cells[row, 3].Value = order.TotalAmount;
                worksheet.Cells[row, 4].Value = order.PaymentStatus;
                worksheet.Cells[row, 5].Value = order.OrderDate.ToString("yyyy-MM-dd");
                row++;
            }

            worksheet.Cells["A1:E1"].Style.Font.Bold = true;
            worksheet.Cells.AutoFitColumns();

            var stream = new MemoryStream(package.GetAsByteArray());
            string fileName = $"Sales_Report_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        public async Task<IActionResult> AllOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Event)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}

using EventTicketing.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventTicketing.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public AccountController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private List<SelectListItem> GetAvailableRoles() => new()
        {
            new SelectListItem { Value = "Customer", Text = "Customer (Book Tickets)" },
            new SelectListItem { Value = "Organizer", Text = "Event Organizer (Publish Events)" }
        };

        [HttpGet]
        public IActionResult Register()
        {
            var viewModel = new RegisterViewModel { AvailableRoles = GetAvailableRoles() };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel viewModel)
        {
            viewModel.AvailableRoles = GetAvailableRoles(); // Keep roles list for re-display

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            bool userExists = await _dbContext.Users.AnyAsync(u => u.Username == viewModel.Input.Username || u.Email == viewModel.Input.Email);
            if (userExists)
            {
                ModelState.AddModelError(string.Empty, "Username or Email is already registered.");
                return View(viewModel);
            }

            var newUser = new User
            {
                FirstName = viewModel.Input.FirstName,
                LastName = viewModel.Input.LastName,
                Username = viewModel.Input.Username,
                Email = viewModel.Input.Email,
                Password = viewModel.Input.Password,
                Role = viewModel.Input.UserRole,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginInputModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _dbContext.Users.FirstOrDefaultAsync(
                u => u.Username == model.Identifier || u.Email == model.Identifier);

            if (user == null || (model.Password != user.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);


            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties { IsPersistent = model.RememberMe });

            return user.Role switch
            {
                "Admin" => RedirectToAction("Index", "AdminDashboard"),
                "Organizer" => RedirectToAction("Index", "OrganizerDashboard"),
                "Customer" => RedirectToAction("Index", "CustomerDashboard"),
                _ => LocalRedirect(returnUrl ?? "/Events/AvailableEvents")
            };
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}

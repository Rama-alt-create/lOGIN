using lOGIN.Data;
using lOGIN.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace lOGIN.Controllers
{
    public class LoginController1 : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<string> _passwordHasher;

        // 🔹 Constructor (Dependency Injection)
        public LoginController1(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<string>();
        }

        // GET
        public IActionResult Index()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult Login(Login model)
        {
            if (ModelState.IsValid)
            {
                // 🔹 Step 1: Get user from DB
                var user = _context.Logins
                    .FirstOrDefault(u => u.Username == model.Username);

                if (user != null)
                {
                    // 🔹 Step 2: Verify password
                    var result = _passwordHasher.VerifyHashedPassword(
                        model.Username,
                        user.PasswordHash,
                        model.PasswordHash
                    );

                    if (result == PasswordVerificationResult.Success)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError("", "Invalid Username or Password");
            }

            return View(model);
        }

        // GET
        public IActionResult CreateUser()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult CreateUser(Login model)
        {
            if (ModelState.IsValid)
            {
                var hasher = new PasswordHasher<string>();

                var user = new Login
                {
                    Username = model.Username,
                    PasswordHash = hasher.HashPassword(model.Username, model.PasswordHash)
                };

                _context.Logins.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}
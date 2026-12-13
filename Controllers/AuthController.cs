using Microsoft.AspNetCore.Mvc;
using StandupBot.Data;
using StandupBot.Models;

namespace StandupBot.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        // GET → Show Login Page
        public IActionResult Login()
        {
            return View();
        }

        // POST → Handle Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _db.Users
                .FirstOrDefault(u => u.Email == email
                              && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password!";
                return View();
            }

            HttpContext.Session.SetString("UserID",   user.UserID.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.Role);

            if (user.Role == "Manager")
                return RedirectToAction("Dashboard", "Manager");
            else
                return RedirectToAction("Submit", "Standup");
        }

        // GET → Show Register Page
        public IActionResult Register()
        {
            return View();
        }

        // POST → Handle Register
        [HttpPost]
        public IActionResult Register(string name, string email,
                                      string password, string role)
        {
            var existingUser = _db.Users
                .FirstOrDefault(u => u.Email == email);

            if (existingUser != null)
            {
                ViewBag.Error = "Email already registered!";
                return View();
            }

            var user = new User
            {
                Name     = name,
                Email    = email,
                Password = password,
                Role     = role
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            ViewBag.Success = "Registration successful! Please login.";
            return View();
        }

        // GET → Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
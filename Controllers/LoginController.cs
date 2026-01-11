using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegisterAndLoginApp.Models;
using System.Text.Json;

namespace RegisterAndLoginApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly Database _db;

        public LoginController(Database db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ProcessLogin(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", loginViewModel);
            }

            var user = await _db.Users.SingleOrDefaultAsync(u => u.Username == loginViewModel.Username);

            if (user != null && user.VerifyPassword(loginViewModel.Password))
            {
                string userJson = JsonSerializer.Serialize(user);
                HttpContext.Session.SetString("User", userJson);

                return View("LoginSuccess", user);
            }

            return View("LoginFailure");
        }
    }
}


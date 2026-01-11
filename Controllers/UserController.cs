using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using RegisterAndLoginApp.Models;
using RegisterAndLoginApp.Filters;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace RegisterAndLoginApp.Controllers
{
    public class UserController : Controller
    {
        private readonly Database _db;

        public UserController(Database db)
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

        [AdminOnlyFilter]
        public IActionResult MembersOnly()
        {
            return View();
        }

        [AdminOnlyFilter]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("User");
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ProcessRegister(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", model);
            }

            bool usernameTaken = await _db.Users.AnyAsync(u => u.Username == model.Username);
            if (usernameTaken)
            {
                ModelState.AddModelError(nameof(model.Username), "That username is already taken.");
                return View("Register", model);
            }

            var newUser = new UserModel
            {
                Username = model.Username,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                State = model.State,
                Sex = model.Sex,
                Age = model.Age,
                Role = model.Role
            };

            newUser.SetPassword(model.Password);

            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();

            return RedirectToAction("RegisterSuccess", new { firstName = newUser.FirstName });
        }

        public IActionResult RegisterSuccess(string firstName)
        {
        
            return View(model: firstName);
        }
        public IActionResult GamePlay()
        {
            return View();
        }
    }
}

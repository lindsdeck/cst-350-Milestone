using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;
using RegisterAndLoginApp.Models;

namespace RegisterAndLoginApp.Filters
{
    public class AdminOnlyFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userJson = context.HttpContext.Session.GetString("User");

            if (string.IsNullOrEmpty(userJson))
            {
                context.Result = new RedirectToActionResult("Index", "User", null);
                return;
            }

            var user = JsonSerializer.Deserialize<UserModel>(userJson);

            if (user == null || user.Role != "Admin")
            {
                context.Result = new ViewResult { ViewName = "AccessDenied" };
                return;
            }
        }
    }
}

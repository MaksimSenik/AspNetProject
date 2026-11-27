using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Controllers.Profile;
using WebApplication1.Models;
using WebApplication1.Views.LogIn;

namespace WebApplication1.Controllers
{
    public class LogInController : Controller
    {
        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Log_In(string login, string password)
        {
            var allProfiles = ProfileRepasitory.GetProfiles();

            foreach (var profile in allProfiles)
            {
                if (profile.Login == login && profile.Password == password)
                {
                    return RedirectToAction("Profile", "Profile", new { id = profile.Id });
                }
            }

            return View("LogIn");
        }

    }

}



using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Controllers.Profile;
using WebApplication1.Models;
using WebApplication1.Views.LogIn;

namespace WebApplication1.Controllers
{
    public class LogInController : Controller
    {
        public IActionResult LogIn() 
        { 
            return View();
        }
        public IActionResult Log_In(string login, string password)
        {
            var allProfiles = ProfileRepasitory.GetProfiles();


            foreach (var profile in allProfiles)
            {

                if (profile.Login == login && profile.Password == password)
                {

                    return Content($"Добро пожаловать, {profile.Login}!");
                }
            }
            return View();

        }
    }
}

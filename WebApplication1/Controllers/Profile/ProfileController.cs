using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlTypes;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using WebApplication1.Models;


namespace WebApplication1.Controllers.Profile
{
    public class ProfileController : Controller
    {
        public IActionResult Profile(int id)
        {
            var allProfiles = ProfileRepasitory.GetProfiles();

            foreach (var profile in allProfiles)
            {
                if (profile.Id == id)
                {
                    return View(profile);
                }
            }

            return RedirectToAction("LogIn", "LogIn");
        }


    }
}

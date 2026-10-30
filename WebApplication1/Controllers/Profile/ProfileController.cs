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
        public IActionResult Profile() 
        {
            ProfileRepasitory.GetProfiles();
            return View(ProfileRepasitory.profiles);
        }
        
    }
}

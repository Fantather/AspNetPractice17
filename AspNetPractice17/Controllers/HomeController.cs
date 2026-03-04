using AspNetPractice17.Data;
using AspNetPractice17.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AspNetPractice17.Controllers
{
    public class HomeController : Controller
    {
        UserManager<IdentityUser> _userManager;
        public HomeController(UserManager<IdentityUser> manager)
        {
            _userManager = manager;
        }
        public IActionResult Index()
        {
            return View(_userManager.Users.ToList());
        }
    }
}

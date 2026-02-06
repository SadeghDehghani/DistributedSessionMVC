using DistributedSessionMVC.Models;
using DistributedSessionMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DistributedSessionMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICurrentUserService _currentUser;

        public HomeController(ILogger<HomeController> logger, ICurrentUserService currentUser)
        {
            _logger = logger;
            _currentUser = currentUser;
        }

        public IActionResult Index()
        {
            if (!_currentUser.IsAuthenticated)
            {


            }

                var userId = HttpContext.Session.GetString(key: "UserId");
            var username = HttpContext.Session.GetString(key: "Username");
            var fullName = HttpContext.Session.GetString(key: "FullName");

            //return Content(
            //    $"UserId: {userId} | Username: {username} | FullName: {fullName}");


            return View();
        }


        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

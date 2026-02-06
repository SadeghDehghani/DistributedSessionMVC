using DistributedSessionMVC.Models;
using DistributedSessionMVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DistributedSessionMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;

        public AccountController(
            SignInManager<User> signInManager,
            UserManager<User> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.UserName,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "نام کاربری یا رمز عبور اشتباه است");
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);

            HttpContext.Session.SetString("UserId", user!.Id);
            HttpContext.Session.SetString("UserName", user.UserName!);

            return RedirectToAction("Index", "Home");
        }


        public IActionResult Login()
        {
            return View();  
        }
        public IActionResult AccessDenied()
        {
            return View();  
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new User
            {
                UserName = model.UserName,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // ✅ Login user after register
            await _signInManager.SignInAsync(user, isPersistent: true);

            // ✅ Store data in Distributed Session (SQL Server)
            HttpContext.Session.SetString("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.UserName!);

            return Ok(new
            {
                Message = "User Registered & Session Saved ✅",
                UserId = user.Id
            });
        }

        public IActionResult Register()
        {

            return View();
        }

    }
}





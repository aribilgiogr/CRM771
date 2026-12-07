using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService auth;

        public AccountController(IAuthService auth)
        {
            this.auth = auth;
        }

        [Authorize(Roles = "SalesPerson")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            return View();
        }

        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var reply = await auth.LoginAsync(model);
                if (reply.IsSuccess)
                {
                    return Redirect(returnUrl ?? "/");
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await auth.RegisterAsync(model);
                if (reply.IsSuccess)
                {
                    return Redirect("/");
                }
                foreach (var err in reply.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> Logout()
        {
            await auth.LogoutAsync();
            return RedirectToAction("login", "account");
        }

        [Authorize]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}

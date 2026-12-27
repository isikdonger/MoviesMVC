#nullable disable
using APP.Authentication.Models;
using APP.Authentication.Services;
using Microsoft.AspNetCore.Mvc;

namespace MoviesMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // GET: /Login
        // Route is changed from /Auth/Login to /Login.
        [Route("~/[action]")]
        public IActionResult Login(string returnUrl)
        {
            // An authenticated user is redirected here (AccessDeniedPath in Program.cs)
            // when the user's role is not authorized for the requested action.
            if (User.Identity.IsAuthenticated && returnUrl is not null)
                ViewBag.AccessDenied = "You are not authorized for this operation!";

            return View(new LoginRequest { ReturnUrl = returnUrl });
        }

        // POST: /Login
        [HttpPost, ValidateAntiForgeryToken, Route("~/[action]")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _authService.Login(request);
                if (response.IsSuccessful)
                {
                    // Only the addresses of this application are accepted
                    // to prevent redirecting to other web sites.
                    if (Url.IsLocalUrl(request.ReturnUrl))
                        return LocalRedirect(request.ReturnUrl);
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", response.Message);
            }
            return View(request);
        }

        // GET: /Logout
        [Route("~/[action]")]
        public async Task<IActionResult> Logout()
        {
            await _authService.Logout();
            return RedirectToAction(nameof(Login));
        }

        // GET: /Register
        [Route("~/[action]")]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Register
        [HttpPost, ValidateAntiForgeryToken, Route("~/[action]")]
        public IActionResult Register(RegisterRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = _authService.Register(request);
                if (response.IsSuccessful)
                {
                    TempData["Message"] = response.Message;
                    return RedirectToAction(nameof(Login));
                }
                ModelState.AddModelError("", response.Message);
            }
            return View(request);
        }
    }
}

using Document_Manager_Frontend.Models.AuthModels;
using Document_Manager_Frontend.Service.Interface;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Document_Manager_Frontend.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // LOGIN
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _authService.LoginAsync(model);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Message!);
                return View(model);
            }

            // 🔹 Crear Claims
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, model.Email!),
            new Claim(ClaimTypes.Email, model.Email!)
        };

            var claimsIdentity = new ClaimsIdentity(claims, "AuthCookie");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // 🔹 Crear Cookie
            await HttpContext.SignInAsync("AuthCookie", claimsPrincipal);

            return RedirectToAction("Index", "Home");
        }

        // REGISTER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _authService.RegisterAsync(model);

            //var response = await _authService.RegisterAsync(model);

            //if (!response.IsSuccess)
            //{
            //    ModelState.AddModelError(string.Empty, response.Message!);
            //    return View(model);
            //}

            return RedirectToAction("RegisterConfirmation");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegisterConfirmation()
        {
            return View();
        }

        // FORGOT PASSWORD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _authService.ForgotPasswordAsync(model);

            //var response = await _authService.ForgotPasswordAsync(model);

            //if (!response.issuccess)
            //{
            //    modelstate.addmodelerror(string.empty, response.message!);
            //  
            //}

            //TempData["SuccessMessage"] = response.Message;

            return RedirectToAction("ForgotEmail");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ForgotEmail()
        {
            return View();
        }

        // RESET PASSWORD
        [HttpPost]

        public async Task<IActionResult> ResetPassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _authService.ResetPasswordAsync(model);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Message!);
                return View(model);
            }

            TempData["SuccessMessage"] = response.Message;

            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            var model = new ChangePasswordModel
            {
                Token = token,
                Email = email
            };

            return View(model);
        }

        // LOGOUT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Elimina cookie de autenticación
            await HttpContext.SignOutAsync("AuthCookie");

            // Elimina token si aún lo usas
            HttpContext.Session.Remove("JWToken");
            
            return RedirectToAction("LoggedOut");
        }

        [HttpGet]
        public IActionResult LoggedOut()
        {
            return View();
        }
    }
}

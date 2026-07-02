using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using PrintingHousePL.Services.Auth;
using PrintingHouseBLL.ViewModels.Auth;

namespace PrintingHousePL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAuthenticationService authenticationService, IEmailSender emailSender, ILogger<AccountController> logger)
        {
            _authenticationService = authenticationService;
            _emailSender = emailSender;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Client");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var result = await _authenticationService.LoginAsync(model);
                if (result.Succeeded)
                {
                    _logger.LogInformation($"User '{model.Email}' logged in successfully.");

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Client");
                }

                ModelState.AddModelError(string.Empty, result.Message ?? "Login failed");
                _logger.LogWarning($"Login failed for user '{model.Email}': {result.Message}");
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Client");
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _authenticationService.RegisterAsync(model);
                if (result.Succeeded)
                {
                    _logger.LogInformation($"User '{model.Email}' registered successfully.");
                    TempData["SuccessMessage"] = "Registration successful! Please log in.";
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError(string.Empty, result.Message ?? "Registration failed");
                _logger.LogWarning($"Registration failed for user '{model.Email}': {result.Message}");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                await _authenticationService.LogoutAsync(userId);
                _logger.LogInformation($"User '{User.Identity?.Name}' logged out.");
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Client");
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _authenticationService.ForgotPasswordAsync(model);

                if (result.Succeeded)
                {
                    // Get the reset token and build callback URL
                    if (!string.IsNullOrEmpty(result.Code))
                    {
                        var callbackUrl = Url.Action("ResetPassword", "Account", 
                            new { email = model.Email, code = result.Code }, 
                            protocol: Request.Scheme);

                        var emailBody = $@"
                            <h2>Reset Your Password</h2>
                            <p>Please click the link below to reset your password:</p>
                            <p><a href='{callbackUrl}'>Reset Password</a></p>
                            <p>Or copy and paste this link in your browser:</p>
                            <p>{callbackUrl}</p>
                            <p>If you did not request this, please ignore this email.</p>";

                        try
                        {
                            await _emailSender.SendEmailAsync(model.Email, "Password Reset Request", emailBody);
                            _logger.LogInformation($"Password reset email sent to: {model.Email}");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error sending password reset email to {model.Email}: {ex.Message}");
                            TempData["ErrorMessage"] = "An error occurred while sending the reset email. Please try again.";
                            return View(model);
                        }
                    }

                    TempData["SuccessMessage"] = result.Message;
                    return RedirectToAction("ForgotPasswordConfirmation");
                }

                TempData["ErrorMessage"] = result.Message;
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string? code = null, string? email = null)
        {
            if (code == null || email == null)
            {
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel 
            { 
                Code = code,
                Email = email 
            };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authenticationService.ResetPasswordAsync(model);
            if (result.Succeeded)
            {
                _logger.LogInformation($"Password reset successfully for email: {model.Email}");
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("ResetPasswordConfirmation");
            }

            ModelState.AddModelError(string.Empty, result.Message ?? "Password reset failed");
            _logger.LogWarning($"Password reset failed for email: {model.Email}");
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }
    }
}


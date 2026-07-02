using Microsoft.AspNetCore.Identity;
using PrintingHouseDAL.Entity;
using PrintingHouseBLL.ViewModels.Auth;
using System.Threading.Tasks;

namespace PrintingHousePL.Services.Auth
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthenticationService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<AuthenticationResult> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                var userExists = await _userManager.FindByEmailAsync(model.Email);
                if (userExists != null)
                {
                    return new AuthenticationResult 
                    { 
                        Succeeded = false, 
                        Message = "User with this email already exists." 
                    };
                }

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    return new AuthenticationResult 
                    { 
                        Succeeded = true, 
                        Message = "Registration successful",
                        UserId = user.Id
                    };
                }

                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthenticationResult 
                { 
                    Succeeded = false, 
                    Message = errors 
                };
            }
            catch (Exception ex)
            {
                return new AuthenticationResult 
                { 
                    Succeeded = false, 
                    Message = $"An error occurred: {ex.Message}" 
                };
            }
        }

        public async Task<AuthenticationResult> LoginAsync(LoginViewModel model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    return new AuthenticationResult 
                    { 
                        Succeeded = false, 
                        Message = "Invalid email or password." 
                    };
                }

                if (!user.IsActive)
                {
                    return new AuthenticationResult 
                    { 
                        Succeeded = false, 
                        Message = "User account is inactive." 
                    };
                }

                var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    user.LastLoginAt = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);

                    return new AuthenticationResult 
                    { 
                        Succeeded = true, 
                        Message = "Login successful",
                        UserId = user.Id
                    };
                }

                return new AuthenticationResult 
                { 
                    Succeeded = false, 
                    Message = "Invalid email or password." 
                };
            }
            catch (Exception ex)
            {
                return new AuthenticationResult 
                { 
                    Succeeded = false, 
                    Message = $"An error occurred: {ex.Message}" 
                };
            }
        }

        public async Task LogoutAsync(string userId)
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<AuthenticationResult> ForgotPasswordAsync(ForgotPasswordViewModel model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    // For security, don't reveal if email exists or not
                    return new AuthenticationResult 
                    { 
                        Succeeded = true, 
                        Message = "إذا كان البريد الإلكتروني موجوداً في النظام، سيتم إرسال رابط إعادة التعيين إليك." 
                    };
                }

                // Generate password reset token
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

                // For now, we'll return the token in the message (in production, send via email)
                // In a real application, you would send this token via email
                var resetCode = System.Web.HttpUtility.UrlEncode(resetToken);

                return new AuthenticationResult 
                { 
                    Succeeded = true, 
                    Message = "تم إرسال رابط إعادة التعيين إلى بريدك الإلكتروني.",
                    Code = resetCode,
                    UserId = user.Id
                };
            }
            catch (Exception ex)
            {
                return new AuthenticationResult 
                { 
                    Succeeded = false, 
                    Message = $"حدث خطأ: {ex.Message}" 
                };
            }
        }

        public async Task<AuthenticationResult> ResetPasswordAsync(ResetPasswordViewModel model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    return new AuthenticationResult 
                    { 
                        Succeeded = false, 
                        Message = "البريد الإلكتروني غير موجود." 
                    };
                }

                // Decode the token
                var decodedToken = System.Web.HttpUtility.UrlDecode(model.Code);
                var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.Password);

                if (result.Succeeded)
                {
                    return new AuthenticationResult 
                    { 
                        Succeeded = true, 
                        Message = "تم إعادة تعيين كلمة المرور بنجاح. يمكنك الآن تسجيل الدخول بكلمة المرور الجديدة.",
                        UserId = user.Id
                    };
                }

                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthenticationResult 
                { 
                    Succeeded = false, 
                    Message = errors 
                };
            }
            catch (Exception ex)
            {
                return new AuthenticationResult 
                { 
                    Succeeded = false, 
                    Message = $"حدث خطأ: {ex.Message}" 
                };
            }
        }
    }
}

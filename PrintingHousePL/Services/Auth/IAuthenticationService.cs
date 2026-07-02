using PrintingHouseBLL.ViewModels.Auth;
using System.Threading.Tasks;

namespace PrintingHousePL.Services.Auth
{
    public interface IAuthenticationService
    {
        Task<AuthenticationResult> RegisterAsync(RegisterViewModel model);
        Task<AuthenticationResult> LoginAsync(LoginViewModel model);
        Task LogoutAsync(string userId);
        Task<AuthenticationResult> ForgotPasswordAsync(ForgotPasswordViewModel model);
        Task<AuthenticationResult> ResetPasswordAsync(ResetPasswordViewModel model);
    }

    public class AuthenticationResult
    {
        public bool Succeeded { get; set; }
        public string? Message { get; set; }
        public string? UserId { get; set; }
        public string? Code { get; set; }
    }
}

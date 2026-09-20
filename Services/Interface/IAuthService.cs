using Document_Manager_Frontend.Models.AuthModels;
using Document_Manager_Frontend.Models.Dtos;
namespace Document_Manager_Frontend.Service.Interface
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginModel model);
        Task<AuthResponse> RegisterAsync(RegisterModel model);
        Task<AuthResponse> ForgotPasswordAsync(ForgotModel model);
        Task<AuthResponse> ResetPasswordAsync(ChangePasswordModel model);
    }
}

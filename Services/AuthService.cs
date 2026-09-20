
using Document_Manager_Frontend.Models.AuthModels;
using Document_Manager_Frontend.Models.Dtos;
using Document_Manager_Frontend.Service.Interface;
using Document_Manager_Frontend.Services.ApiClient;

namespace Document_Manager_Frontend.Service
{
    public class AuthService : IAuthService
    {
        private readonly ApiClient _apiClient;
        private readonly IHttpContextAccessor _context;

        public AuthService(ApiClient apiClient,
                           IHttpContextAccessor context, 
                           HttpClient httpClient)
        {
            _apiClient = apiClient;
            _context = context;
        }

        public async Task<AuthResponse> LoginAsync(LoginModel model)
        {
            var response = await _apiClient.PostAsync("api/auth/login", model);

            if (!response.IsSuccessStatusCode)
            {
                return new AuthResponse
                {
                    IsSuccess = false,
                    Message = "Credenciales incorrectas"
                };
            }

            var result = await response.Content
                .ReadFromJsonAsync<AuthResponse>();

            _context.HttpContext!
                .Session.SetString("JWToken", result!.Token!);

            result.IsSuccess = true;

            return result;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterModel model)
        {
            var response = await _apiClient
                .PostAsync("api/auth/register", model);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                return new AuthResponse
                {
                    IsSuccess = false,
                    Message = string.IsNullOrEmpty(error)
                        ? "Error al registrar el usuario"
                        : error
                };
            }

            var result = await response.Content
                .ReadFromJsonAsync<AuthResponse>();

            return result ?? new AuthResponse
            {
                IsSuccess = true,
                Message = "Usuario registrado correctamente"
            };
        }

        public async Task<AuthResponse> ForgotPasswordAsync(ForgotModel model)
        {
            var response = await _apiClient
                .PostAsync("api/auth/forgot-password", model);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                return new AuthResponse
                {
                    IsSuccess = false,
                    Message = string.IsNullOrEmpty(error)
                        ? "Error al enviar el correo de recuperación"
                        : error
                };
            }

            var result = await response.Content
                .ReadFromJsonAsync<AuthResponse>();

            return result ?? new AuthResponse
            {
                IsSuccess = true,
                Message = "Correo de recuperación enviado correctamente"
            };
        }

        public async Task<AuthResponse> ResetPasswordAsync(ChangePasswordModel model)
        {
            var response = await _apiClient
                .PostAsync("api/auth/reset-password", new
                {
                    email = model.Email,
                    token = model.Token,
                    newPassword = model.NewPassword
                });

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                return new AuthResponse
                {
                    IsSuccess = false,
                    Message = string.IsNullOrEmpty(error)
                        ? "Error al restablecer la contraseña"
                        : error
                };
            }

            var result = await response.Content
                .ReadFromJsonAsync<AuthResponse>();

            return result ?? new AuthResponse
            {
                IsSuccess = true,
                Message = "Contraseña restablecida correctamente"
            };
        }
    }
}

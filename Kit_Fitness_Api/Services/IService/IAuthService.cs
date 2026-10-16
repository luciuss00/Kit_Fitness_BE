using Kit_Fitness_Api.DTOs.Req.Auth;
using Kit_Fitness_Api.DTOs.Res.Auth;

namespace Kit_Fitness_Api.Services.IService
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterRequest req);
        Task<AuthResponse> LoginAsync(LoginRequest req);
        Task ForgotPasswordAsync(ForgotPasswordRequest req);
        Task ResetPasswordAsync(ResetPasswordRequest req, long accountId);
        Task<AuthResponse> RefreshTokenAsync(string refreshToken);
    }
}

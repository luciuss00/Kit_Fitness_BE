using Kit_Fitness_Api.DTOs.Res.User;

namespace Kit_Fitness_Api.DTOs.Res.Auth
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public UserSummaryResponse User { get; set; } = null!;
    }
}

namespace Kit_Fitness_Api.DTOs.Req.Auth
{
    public class ResetPasswordRequest
    {
        public string Email { get; set; }

        //public string otp { get; set; }
        public string NewPassword { get; set; } = null!;
        public string ConfirmNewPassword { get; set; } = null!;
    }
}

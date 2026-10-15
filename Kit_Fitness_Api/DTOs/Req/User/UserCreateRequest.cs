namespace Kit_Fitness_Api.DTOs.Req.User
{
    public class UserCreateRequest
    {
        public string? UserName { get; set; }
        public int? TargetCalories { get; set; }
        public decimal? Height { get; set; }
        public decimal? Weight { get; set; }
        public string? UserType { get; set; }
        public int MealPerDay { get; set; } = 3;
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? ActivityLevel { get; set; }
        public string? Goal { get; set; }
        public double? WeeklyRateKg { get; set; }
        public double? TargetWeightKg { get; set; }
    }
}

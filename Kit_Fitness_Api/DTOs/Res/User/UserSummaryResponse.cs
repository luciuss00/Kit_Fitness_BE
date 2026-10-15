namespace Kit_Fitness_Api.DTOs.Res.User
{
    public class UserSummaryResponse
    {
        public long Id { get; set; }
        public string? UserName { get; set; }
        public int? TargetCalories { get; set; }
        public decimal? Height { get; set; }
        public decimal? Weight { get; set; }
        public string UserType { get; set; } = null!;
        public int MealPerDay { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? ActivityLevel { get; set; }
        public string? Goal { get; set; }
        public double? WeeklyRateKg { get; set; }
        public double? TargetWeightKg { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}

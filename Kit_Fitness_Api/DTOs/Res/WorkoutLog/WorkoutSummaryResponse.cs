namespace Kit_Fitness_Api.DTOs.Res.WorkoutLog;

public class WorkoutSummaryResponse
{
    public string Period { get; set; } = null!;
    public int TotalDurationMinutes { get; set; }
    public int TotalBurnedCalories { get; set; }
}

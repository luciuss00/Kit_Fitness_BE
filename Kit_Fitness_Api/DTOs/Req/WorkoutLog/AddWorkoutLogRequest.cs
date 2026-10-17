namespace Kit_Fitness_Api.DTOs.Req.WorkoutLog;

public class AddWorkoutLogRequest
{
    public DateTime? LogDate { get; set; }
    public string ExerciseName { get; set; } = null!;
    public int DurationMinutes { get; set; }
    public int BurnedCalories { get; set; }
}

using System;

namespace Kit_Fitness_Api.DTOs.Res.WorkoutLog;

public class WorkoutLogResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string ExerciseName { get; set; } = null!;
    public int DurationMinutes { get; set; }
    public int BurnedCalories { get; set; }
    public DateOnly LogDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

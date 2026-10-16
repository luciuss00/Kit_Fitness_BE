namespace Kit_Fitness_Api.DTOs.Req.DailyLog;

public class CreateDailyLogRequest
{
    public DateOnly LogDate { get; set; }
    public string MealType { get; set; } = null!;
}

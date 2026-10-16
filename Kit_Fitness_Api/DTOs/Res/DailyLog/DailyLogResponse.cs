namespace Kit_Fitness_Api.DTOs.Res.DailyLog;

public class DailyLogResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public DateOnly LogDate { get; set; }
    public string MealType { get; set; } = null!;
    public int TotalCalories { get; set; }
    public int TotalProtein { get; set; }
    public int TotalCarbs { get; set; }
    public int TotalFat { get; set; }
    public List<LogItemResponse> Items { get; set; } = new List<LogItemResponse>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

namespace Kit_Fitness_Api.DTOs.Res.DailyLog;

public class LogItemResponse
{
    public long Id { get; set; }
    public long DailyLogId { get; set; }
    public long FoodId { get; set; }
    public string FoodName { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string TimeSlot { get; set; } = null!;
    public int FoodCalories { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

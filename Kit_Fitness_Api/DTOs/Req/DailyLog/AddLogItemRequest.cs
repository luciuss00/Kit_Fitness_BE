namespace Kit_Fitness_Api.DTOs.Req.DailyLog;

public class AddLogItemRequest
{
    public long DailyLogId { get; set; }
    public long FoodId { get; set; }
    public decimal Quantity { get; set; }
    public string TimeSlot { get; set; } = "";
}

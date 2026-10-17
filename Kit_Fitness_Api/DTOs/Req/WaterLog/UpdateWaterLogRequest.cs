namespace Kit_Fitness_Api.DTOs.Req.WaterLog;

public class UpdateWaterLogRequest
{
    public DateTime? LogDate { get; set; }
    public int IntakeMl { get; set; }
    public int? GoalMl { get; set; }
}

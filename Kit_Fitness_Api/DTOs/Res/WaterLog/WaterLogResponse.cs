using System;

namespace Kit_Fitness_Api.DTOs.Res.WaterLog;

public class WaterLogResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public DateOnly LogDate { get; set; }
    public int IntakeMl { get; set; }
    public int GoalMl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

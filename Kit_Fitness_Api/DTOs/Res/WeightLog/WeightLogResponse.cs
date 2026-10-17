using System;

namespace Kit_Fitness_Api.DTOs.Res.WeightLog;

public class WeightLogResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public decimal Weight { get; set; }
    public DateOnly LogDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

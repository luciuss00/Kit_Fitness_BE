namespace Kit_Fitness_Api.DTOs.Req.WeightLog;

public class AddWeightLogRequest
{
    public DateTime? LogDate { get; set; }
    public decimal Weight { get; set; }
    public string? Notes { get; set; }
}

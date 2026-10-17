namespace Kit_Fitness_Api.DTOs.Req.WeightLog;

public class UpdateWeightLogRequest
{
    public decimal Weight { get; set; }
    public string? Notes { get; set; }
}

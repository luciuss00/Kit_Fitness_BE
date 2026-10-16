using System;

namespace Kit_Fitness_Api.DTOs.Req.Food;

public class CreateFoodRequest
{
    public string Name { get; set; } = null!;
    public string? Unit { get; set; }
    public decimal Fat { get; set; }
    public decimal Carbs { get; set; }
    public decimal Protein { get; set; }
    public int Calories { get; set; }
    public string? TrafficLight { get; set; }
    public bool IsCustom { get; set; }
    public string? Type { get; set; }
}

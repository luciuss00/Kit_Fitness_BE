using System;
namespace Kit_Fitness_Api.DTOs.Req.Menu;

public class MenuItemCreateRequest
{
    public string DayOfWeek { get; set; } = null!;
    public string MealType { get; set; } = null!;
    public long FoodId { get; set; }
    public decimal Quantity { get; set; }
}

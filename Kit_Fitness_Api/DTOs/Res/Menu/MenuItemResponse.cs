namespace Kit_Fitness_Api.DTOs.Res.Menu;

public class MenuItemResponse
{
    public long Id { get; set; }
    public string DayOfWeek { get; set; } = null!;
    public string MealType { get; set; } = null!;
    public long FoodId { get; set; }
    public string FoodName { get; set; } = null!;
    public decimal Quantity { get; set; }

    public string TrafficLight { get; set; } = null!;
}

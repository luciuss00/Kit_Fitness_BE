using System.Collections.Generic;

namespace Kit_Fitness_Api.DTOs.Req.Menu;

public class UpdateMenuRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int? TargetCalories { get; set; }
    public string? ImageUrl { get; set; }
    public bool? IsSystem { get; set; }
    // If provided, replace the menu items with this list
    public List<MenuItemCreateRequest>? Items { get; set; }
}

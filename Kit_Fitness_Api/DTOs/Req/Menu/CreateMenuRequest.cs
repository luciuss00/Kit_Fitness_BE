using System.Collections.Generic;

namespace Kit_Fitness_Api.DTOs.Req.Menu;

public class CreateMenuRequest
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int? TargetCalories { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsSystem { get; set; }
    public List<MenuItemCreateRequest>? Items { get; set; }
}

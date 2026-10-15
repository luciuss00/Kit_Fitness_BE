using System;
using System.Collections.Generic;

namespace Kit_Fitness_Api.DTOs.Res.Menu;

public class MenuDetailResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public int? TargetCalories { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsSystem { get; set; }
    public long? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<MenuItemResponse> Items { get; set; } = new List<MenuItemResponse>();
}

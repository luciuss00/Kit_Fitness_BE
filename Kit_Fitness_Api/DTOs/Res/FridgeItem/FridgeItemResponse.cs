using System;

namespace Kit_Fitness_Api.DTOs.Res.FridgeItem;

public class FridgeItemResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long? FoodId { get; set; }
    public string? FoodName { get; set; }
    public decimal Quantity { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string StorageType { get; set; } = null!;
    public DateTime? LastNotifiedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

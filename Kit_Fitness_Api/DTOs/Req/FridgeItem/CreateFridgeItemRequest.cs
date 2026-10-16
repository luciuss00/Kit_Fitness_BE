namespace Kit_Fitness_Api.DTOs.Req.FridgeItem;

public class CreateFridgeItemRequest
{
    public long? FoodId { get; set; }
    public decimal Quantity { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string StorageType { get; set; } = "CHILL";
}

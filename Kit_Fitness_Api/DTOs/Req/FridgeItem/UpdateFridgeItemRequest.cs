namespace Kit_Fitness_Api.DTOs.Req.FridgeItem;

public class UpdateFridgeItemRequest
{
    public decimal? Quantity { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string? StorageType { get; set; }
}

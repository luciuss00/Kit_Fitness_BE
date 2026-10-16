using Kit_Fitness_Api.DTOs.Req.FridgeItem;
using Kit_Fitness_Api.DTOs.Res.FridgeItem;

namespace Kit_Fitness_Api.Services.IService;

public interface IFridgeItemService
{
    Task<List<FridgeItemResponse>> GetAllAsync(long userId, string? storageType = null);
    Task<FridgeItemResponse?> GetByIdAsync(long id, long userId);
    Task<FridgeItemResponse> CreateAsync(CreateFridgeItemRequest req, long userId);
    Task<FridgeItemResponse?> UpdateAsync(long id, UpdateFridgeItemRequest req, long userId);
    Task<bool> DeleteAsync(long id, long userId);
    Task<List<FridgeItemResponse>> GetExpiringAsync(long userId, int daysThreshold = 3);
}

using Kit_Fitness_Api.DTOs.Req.Food;
using Kit_Fitness_Api.DTOs.Res;
using Kit_Fitness_Api.DTOs.Res.Food;

namespace Kit_Fitness_Api.Services.IService;

public interface IFoodService
{
    Task<PagedResult<FoodResponse>> GetFoodsAsync(long? afterId, int limit, string? q, string? type);
    Task<FoodResponse?> GetByIdAsync(long id);
    Task<FoodResponse> CreateAsync(CreateFoodRequest req, long? userId, bool isAdmin);
    Task<FoodResponse?> UpdateAsync(long id, UpdateFoodRequest req, long? userId, bool isAdmin);
    Task<bool> DeleteAsync(long id, long? userId, bool isAdmin);
}

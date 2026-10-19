using Kit_Fitness_Api.DTOs.Req.Menu;
using Kit_Fitness_Api.DTOs.Res;
using Kit_Fitness_Api.DTOs.Res.Menu;

namespace Kit_Fitness_Api.Services.IService
{
    public interface IMenuService
    {
        Task<PagedResult<MenuSummaryResponse>> GetMenusAsync(long? afterId, int limit, string? category, string? search, string? source, long? userId);
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task<MenuDetailResponse?> GetByIdAsync(long id);
        Task<MenuDetailResponse> CreateAsync(CreateMenuRequest req, long? userId);
        Task<MenuDetailResponse?> UpdateAsync(long id, UpdateMenuRequest req, long? userId);
        Task<bool> DeleteAsync(long id, long? userId);
    }
}

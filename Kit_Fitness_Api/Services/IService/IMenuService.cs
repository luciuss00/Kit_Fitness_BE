using Kit_Fitness_Api.DTOs.Req.Menu;
using Kit_Fitness_Api.DTOs.Res.Menu;
using System.Collections.Generic;

namespace Kit_Fitness_Api.Services.IService
{
    public interface IMenuService
    {
        Task<IEnumerable<MenuSummaryResponse>> GetMenusAsync(string? category, string? search, string? source, long? userId);
        Task<MenuDetailResponse?> GetByIdAsync(long id);
        Task<MenuDetailResponse> CreateAsync(CreateMenuRequest req, long? userId);
        Task<MenuDetailResponse?> UpdateAsync(long id, UpdateMenuRequest req, long? userId);
        Task<bool> DeleteAsync(long id, long? userId);
    }
}

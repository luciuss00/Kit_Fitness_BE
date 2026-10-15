using Kit_Fitness_Api.DTOs.Res.UserActiveMenu;

namespace Kit_Fitness_Api.Services.IService;

public interface IUserActiveMenuService
{
    Task<UserActiveMenuResponse> ActivateAsync(long userId, long menuId);
    Task<UserActiveMenuResponse?> GetCurrentAsync(long userId);
    Task<bool> DeactivateAsync(long userId);
}

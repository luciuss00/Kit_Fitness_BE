using Kit_Fitness_Api.DTOs.Req.User;
using Kit_Fitness_Api.DTOs.Res.User;

namespace Kit_Fitness_Api.Services.IService
{
    public interface IUserService
    {
        Task<UserSummaryResponse?> GetProfileAsync(long id);
        Task<UserSummaryResponse?> UpdateProfileAsync(long id, UserUpdateRequest req);
    }
}

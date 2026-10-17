using Kit_Fitness_Api.DTOs.Req.WorkoutLog;
using Kit_Fitness_Api.DTOs.Res.WorkoutLog;

namespace Kit_Fitness_Api.Services.IService;

public interface IWorkoutLogService
{
    Task<IEnumerable<WorkoutLogResponse>> GetWorkoutLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null);
    Task<WorkoutLogResponse?> AddWorkoutLogAsync(AddWorkoutLogRequest req, long userId);
    Task<WorkoutLogResponse?> UpdateWorkoutLogAsync(long id, UpdateWorkoutLogRequest req, long userId);
    Task<bool> DeleteWorkoutLogAsync(long id, long userId);
    Task<WorkoutSummaryResponse> GetSummaryAsync(long userId, string period, DateOnly? date = null);
}

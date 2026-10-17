using Kit_Fitness_Api.DTOs.Req.WaterLog;
using Kit_Fitness_Api.DTOs.Res.WaterLog;
using System;
using System.Collections.Generic;

namespace Kit_Fitness_Api.Services.IService;

public interface IWaterLogService
{
    Task<IEnumerable<WaterLogResponse>> GetWaterLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null);
    Task<WaterLogResponse?> AddIntakeAsync(AddWaterLogRequest req, long userId);
    Task<WaterLogResponse?> UpdateIntakeAsync(UpdateWaterLogRequest req, long userId);
    Task<WaterLogResponse?> UpdateGoalAsync(UpdateWaterGoalRequest req, long userId);
}

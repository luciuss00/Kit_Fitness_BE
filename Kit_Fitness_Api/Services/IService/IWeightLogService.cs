using Kit_Fitness_Api.DTOs.Req.WeightLog;
using Kit_Fitness_Api.DTOs.Res.WeightLog;
using System;
using System.Collections.Generic;

namespace Kit_Fitness_Api.Services.IService;

public interface IWeightLogService
{
    Task<IEnumerable<WeightLogResponse>> GetWeightLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null);
    Task<WeightLogResponse?> GetLatestWeightLogAsync(long userId);
    Task<WeightLogResponse?> AddWeightLogAsync(AddWeightLogRequest req, long userId);
    Task<WeightLogResponse?> UpdateWeightLogAsync(long id, UpdateWeightLogRequest req, long userId);
    Task<bool> DeleteWeightLogAsync(long id, long userId);
}

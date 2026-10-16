using Kit_Fitness_Api.DTOs.Req.DailyLog;
using Kit_Fitness_Api.DTOs.Res.DailyLog;
using System;
using System.Collections.Generic;

namespace Kit_Fitness_Api.Services.IService;

public interface IDailyLogService
{
    Task<IEnumerable<DailyLogResponse>> GetDailyLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null);
    Task<DailyLogResponse> CreateOrGetAsync(CreateDailyLogRequest req, long userId);
    Task<IEnumerable<LogItemResponse>> GetItemsAsync(long dailyLogId, long userId);
    Task<LogItemResponse?> AddItemAsync(AddLogItemRequest req, long userId);
    Task<LogItemResponse?> UpdateItemAsync(long itemId, UpdateLogItemRequest req, long userId);
    Task<bool> DeleteItemAsync(long itemId, long userId);
    Task SyncMenuAsync(long userId);
}

using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.WaterLog;
using Kit_Fitness_Api.DTOs.Res.WaterLog;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class WaterLogImpl : IWaterLogService
{
    private readonly KitFitnessContext _context;
    private const int DefaultGoalMl = 2000;

    public WaterLogImpl(KitFitnessContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WaterLogResponse>> GetWaterLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var query = _context.WaterLogs.AsNoTracking().Where(w => !w.IsDeleted && w.UserId == userId).AsQueryable();

        if (logDate.HasValue) query = query.Where(w => w.LogDate == logDate.Value);
        if (startDate.HasValue) query = query.Where(w => w.LogDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(w => w.LogDate <= endDate.Value);

        var list = await query.OrderBy(w => w.LogDate).ToListAsync();
        return list.Select(MapToResponse).ToList();
    }

    public async Task<WaterLogResponse?> AddIntakeAsync(AddWaterLogRequest req, long userId)
    {
        var date = req.LogDate.HasValue ? DateOnly.FromDateTime(req.LogDate.Value.Date) : DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var wl = await _context.WaterLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.UserId == userId && w.LogDate == date);
        if (wl == null)
        {
            wl = new WaterLog
            {
                UserId = userId,
                LogDate = date,
                IntakeMl = req.IntakeMl,
                GoalMl = req.GoalMl ?? DefaultGoalMl,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _context.WaterLogs.Add(wl);
        }
        else
        {
            wl.IntakeMl += req.IntakeMl;
            if (req.GoalMl.HasValue) wl.GoalMl = req.GoalMl.Value;
            wl.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return MapToResponse(wl);
    }

    public async Task<WaterLogResponse?> UpdateIntakeAsync(UpdateWaterLogRequest req, long userId)
    {
        var date = req.LogDate.HasValue ? DateOnly.FromDateTime(req.LogDate.Value.Date) : DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var wl = await _context.WaterLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.UserId == userId && w.LogDate == date);
        if (wl == null)
        {
            wl = new WaterLog
            {
                UserId = userId,
                LogDate = date,
                IntakeMl = req.IntakeMl,
                GoalMl = req.GoalMl ?? DefaultGoalMl,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _context.WaterLogs.Add(wl);
        }
        else
        {
            wl.IntakeMl = req.IntakeMl;
            if (req.GoalMl.HasValue) wl.GoalMl = req.GoalMl.Value;
            wl.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return MapToResponse(wl);
    }

    public async Task<WaterLogResponse?> UpdateGoalAsync(UpdateWaterGoalRequest req, long userId)
    {
        var date = req.LogDate.HasValue ? DateOnly.FromDateTime(req.LogDate.Value.Date) : DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var wl = await _context.WaterLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.UserId == userId && w.LogDate == date);
        if (wl == null)
        {
            wl = new WaterLog
            {
                UserId = userId,
                LogDate = date,
                IntakeMl = 0,
                GoalMl = req.GoalMl,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _context.WaterLogs.Add(wl);
        }
        else
        {
            wl.GoalMl = req.GoalMl;
            wl.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return MapToResponse(wl);
    }

    private WaterLogResponse MapToResponse(WaterLog w)
    {
        return new WaterLogResponse
        {
            Id = w.Id,
            UserId = w.UserId,
            LogDate = w.LogDate,
            IntakeMl = w.IntakeMl,
            GoalMl = w.GoalMl,
            CreatedAt = w.CreatedAt,
            UpdatedAt = w.UpdatedAt
        };
    }
}

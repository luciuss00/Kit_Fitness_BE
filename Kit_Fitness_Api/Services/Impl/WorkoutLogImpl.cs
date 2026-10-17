using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.WorkoutLog;
using Kit_Fitness_Api.DTOs.Res.WorkoutLog;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class WorkoutLogImpl : IWorkoutLogService
{
    private readonly KitFitnessContext _context;

    public WorkoutLogImpl(KitFitnessContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WorkoutLogResponse>> GetWorkoutLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var query = _context.WorkoutLogs.AsNoTracking().Where(w => !w.IsDeleted && w.UserId == userId).AsQueryable();

        if (logDate.HasValue) query = query.Where(w => w.LogDate == logDate.Value);
        if (startDate.HasValue) query = query.Where(w => w.LogDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(w => w.LogDate <= endDate.Value);

        var list = await query.OrderBy(w => w.LogDate).ToListAsync();
        return list.Select(MapToResponse).ToList();
    }

    public async Task<WorkoutLogResponse?> AddWorkoutLogAsync(AddWorkoutLogRequest req, long userId)
    {
        var date = req.LogDate.HasValue ? DateOnly.FromDateTime(req.LogDate.Value.Date) : DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var wl = await _context.WorkoutLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.UserId == userId && w.LogDate == date && w.ExerciseName == req.ExerciseName);
        if (wl == null)
        {
            wl = new WorkoutLog
            {
                UserId = userId,
                LogDate = date,
                ExerciseName = req.ExerciseName,
                DurationMinutes = req.DurationMinutes,
                BurnedCalories = req.BurnedCalories,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _context.WorkoutLogs.Add(wl);
        }
        else
        {
            wl.DurationMinutes = req.DurationMinutes;
            wl.BurnedCalories = req.BurnedCalories;
            wl.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return MapToResponse(wl);
    }

    public async Task<WorkoutLogResponse?> UpdateWorkoutLogAsync(long id, UpdateWorkoutLogRequest req, long userId)
    {
        var wl = await _context.WorkoutLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.Id == id && w.UserId == userId);
        if (wl == null) return null;

        wl.ExerciseName = req.ExerciseName;
        wl.DurationMinutes = req.DurationMinutes;
        wl.BurnedCalories = req.BurnedCalories;
        wl.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToResponse(wl);
    }

    public async Task<bool> DeleteWorkoutLogAsync(long id, long userId)
    {
        var wl = await _context.WorkoutLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.Id == id && w.UserId == userId);
        if (wl == null) return false;

        wl.IsDeleted = true;
        wl.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<WorkoutSummaryResponse> GetSummaryAsync(long userId, string period, DateOnly? date = null)
    {
        var target = date ?? DateOnly.FromDateTime(DateTime.UtcNow.Date);
        IQueryable<WorkoutLog> query = _context.WorkoutLogs.AsNoTracking().Where(w => !w.IsDeleted && w.UserId == userId);

        DateOnly start;
        DateOnly end;
        period = (period ?? "day").ToLowerInvariant();
        if (period == "week")
        {
            // ISO week start Monday
            var dt = target.ToDateTime(TimeOnly.MinValue);
            int diff = (7 + (dt.DayOfWeek - DayOfWeek.Monday)) % 7;
            var monday = dt.AddDays(-diff).Date;
            start = DateOnly.FromDateTime(monday);
            end = DateOnly.FromDateTime(monday.AddDays(6));
        }
        else if (period == "month")
        {
            start = new DateOnly(target.Year, target.Month, 1);
            var days = DateTime.DaysInMonth(target.Year, target.Month);
            end = new DateOnly(target.Year, target.Month, days);
        }
        else
        {
            start = target;
            end = target;
            period = "day";
        }

        var list = await query.Where(w => w.LogDate >= start && w.LogDate <= end).ToListAsync();
        var totalDuration = list.Sum(x => x.DurationMinutes);
        var totalCalories = list.Sum(x => x.BurnedCalories);

        return new WorkoutSummaryResponse
        {
            Period = period,
            TotalDurationMinutes = totalDuration,
            TotalBurnedCalories = totalCalories
        };
    }

    private WorkoutLogResponse MapToResponse(WorkoutLog w)
    {
        return new WorkoutLogResponse
        {
            Id = w.Id,
            UserId = w.UserId,
            ExerciseName = w.ExerciseName,
            DurationMinutes = w.DurationMinutes,
            BurnedCalories = w.BurnedCalories,
            LogDate = w.LogDate,
            CreatedAt = w.CreatedAt,
            UpdatedAt = w.UpdatedAt
        };
    }
}

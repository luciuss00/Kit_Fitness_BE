using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.WeightLog;
using Kit_Fitness_Api.DTOs.Res.WeightLog;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class WeightLogImpl : IWeightLogService
{
    private readonly KitFitnessContext _context;

    public WeightLogImpl(KitFitnessContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WeightLogResponse>> GetWeightLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var query = _context.WeightLogs.AsNoTracking().Where(w => !w.IsDeleted && w.UserId == userId).AsQueryable();

        if (logDate.HasValue) query = query.Where(w => w.LogDate == logDate.Value);
        if (startDate.HasValue) query = query.Where(w => w.LogDate >= startDate.Value);
        if (endDate.HasValue) query = query.Where(w => w.LogDate <= endDate.Value);

        var list = await query.OrderBy(w => w.LogDate).ToListAsync();
        return list.Select(MapToResponse).ToList();
    }

    public async Task<WeightLogResponse?> GetLatestWeightLogAsync(long userId)
    {
        var w = await _context.WeightLogs.AsNoTracking().Where(x => !x.IsDeleted && x.UserId == userId)
            .OrderByDescending(x => x.LogDate).FirstOrDefaultAsync();
        if (w == null) return null;
        return MapToResponse(w);
    }

    public async Task<WeightLogResponse?> AddWeightLogAsync(AddWeightLogRequest req, long userId)
    {
        var date = req.LogDate.HasValue ? DateOnly.FromDateTime(req.LogDate.Value.Date) : DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var wl = await _context.WeightLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.UserId == userId && w.LogDate == date);
        if (wl == null)
        {
            wl = new WeightLog
            {
                UserId = userId,
                LogDate = date,
                Weight = req.Weight,
                Notes = req.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _context.WeightLogs.Add(wl);
        }
        else
        {
            wl.Weight = req.Weight;
            wl.Notes = req.Notes;
            wl.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return MapToResponse(wl);
    }

    public async Task<WeightLogResponse?> UpdateWeightLogAsync(long id, UpdateWeightLogRequest req, long userId)
    {
        var wl = await _context.WeightLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.Id == id && w.UserId == userId);
        if (wl == null) return null;

        wl.Weight = req.Weight;
        wl.Notes = req.Notes;
        wl.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToResponse(wl);
    }

    public async Task<bool> DeleteWeightLogAsync(long id, long userId)
    {
        var wl = await _context.WeightLogs.FirstOrDefaultAsync(w => !w.IsDeleted && w.Id == id && w.UserId == userId);
        if (wl == null) return false;

        wl.IsDeleted = true;
        wl.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    private WeightLogResponse MapToResponse(WeightLog w)
    {
        return new WeightLogResponse
        {
            Id = w.Id,
            UserId = w.UserId,
            Weight = w.Weight,
            LogDate = w.LogDate,
            Notes = w.Notes,
            CreatedAt = w.CreatedAt,
            UpdatedAt = w.UpdatedAt
        };
    }
}

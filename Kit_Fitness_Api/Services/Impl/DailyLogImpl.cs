using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.DailyLog;
using Kit_Fitness_Api.DTOs.Res.DailyLog;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class DailyLogImpl : IDailyLogService
{
    private readonly KitFitnessContext _context;
    private readonly IMenuService _menuService;
    private readonly IUserActiveMenuService _userActiveMenuService;

    public DailyLogImpl(KitFitnessContext context, IMenuService menuService, IUserActiveMenuService userActiveMenuService)
    {
        _context = context;
        _menuService = menuService;
        _userActiveMenuService = userActiveMenuService;
    }

    public async Task<IEnumerable<DailyLogResponse>> GetDailyLogsAsync(long userId, DateOnly? logDate = null, DateOnly? startDate = null, DateOnly? endDate = null)
    {
        //var query = _context.DailyLogs.AsNoTracking().Where(d => !d.IsDeleted && d.UserId == userId).Include(d => d.LogItems).ThenInclude(li => li.Food).AsQueryable();
        var query = _context.DailyLogs
        .AsNoTracking()
        .Where(d => !d.IsDeleted && d.UserId == userId)
        .Include(d => d.LogItems.Where(li => !li.IsDeleted))
        .ThenInclude(li => li.Food)
        .AsQueryable();

        if (logDate.HasValue)
            query = query.Where(d => d.LogDate == logDate.Value);
        if (startDate.HasValue)
            query = query.Where(d => d.LogDate >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(d => d.LogDate <= endDate.Value);

        var list = await query.OrderBy(d => d.LogDate).ToListAsync();
        return list.Select(MapToResponse).ToList();
    }

    public async Task<DailyLogResponse> CreateOrGetAsync(CreateDailyLogRequest req, long userId)
    {
        var existing = await _context.DailyLogs.Include(d => d.LogItems).ThenInclude(li => li.Food)
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.UserId == userId && d.LogDate == req.LogDate && d.MealType == req.MealType);
        if (existing != null) return MapToResponse(existing);

        var dl = new DailyLog
        {
            UserId = userId,
            LogDate = req.LogDate,
            MealType = req.MealType,
            TotalCalories = 0,
            TotalProtein = 0,
            TotalCarbs = 0,
            TotalFat = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.DailyLogs.Add(dl);
        await _context.SaveChangesAsync();
        return MapToResponse(dl);
    }

    public async Task<IEnumerable<LogItemResponse>> GetItemsAsync(long dailyLogId, long userId)
    {
        var dl = await _context.DailyLogs.AsNoTracking().FirstOrDefaultAsync(d => d.Id == dailyLogId && !d.IsDeleted && d.UserId == userId);
        if (dl == null) return Enumerable.Empty<LogItemResponse>();

        var items = await _context.LogItems.AsNoTracking().Where(li => !li.IsDeleted && li.DailyLogId == dailyLogId).Include(li => li.Food).ToListAsync();
        return items.Select(MapItemToResponse).ToList();
    }

    public async Task<LogItemResponse?> AddItemAsync(AddLogItemRequest req, long userId)
    {
        var dl = await _context.DailyLogs.FirstOrDefaultAsync(d => d.Id == req.DailyLogId && !d.IsDeleted && d.UserId == userId);
        if (dl == null) return null;

        var food = await _context.Foods.FirstOrDefaultAsync(f => f.Id == req.FoodId && !f.IsDeleted);
        if (food == null) return null;

        var li = new LogItem
        {
            DailyLogId = dl.Id,
            FoodId = req.FoodId,
            Quantity = req.Quantity,
            TimeSlot = string.IsNullOrWhiteSpace(req.TimeSlot) ? dl.MealType : req.TimeSlot,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.LogItems.Add(li);
        await _context.SaveChangesAsync();

        await RecalculateTotalsAsync(dl.Id);

        await _context.Entry(li).Reference(x => x.Food).LoadAsync();
        return MapItemToResponse(li);
    }

    public async Task<LogItemResponse?> UpdateItemAsync(long itemId, UpdateLogItemRequest req, long userId)
    {
        var li = await _context.LogItems.Include(x => x.DailyLog).FirstOrDefaultAsync(x => x.Id == itemId && !x.IsDeleted);
        if (li == null || li.DailyLog.UserId != userId) return null;

        if (req.Quantity.HasValue) li.Quantity = req.Quantity.Value;
        if (!string.IsNullOrWhiteSpace(req.TimeSlot)) li.TimeSlot = req.TimeSlot!;
        li.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await RecalculateTotalsAsync(li.DailyLogId);

        await _context.Entry(li).Reference(x => x.Food).LoadAsync();
        return MapItemToResponse(li);
    }

    public async Task<bool> DeleteItemAsync(long itemId, long userId)
    {
        var li = await _context.LogItems.Include(x => x.DailyLog).FirstOrDefaultAsync(x => x.Id == itemId && !x.IsDeleted);
        if (li == null || li.DailyLog.UserId != userId) return false;

        li.IsDeleted = true;
        li.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await RecalculateTotalsAsync(li.DailyLogId);
        return true;
    }

    public async Task SyncMenuAsync(long userId)
    {
        var active = await _userActiveMenuService.GetCurrentAsync(userId);
        if (active == null) return;

        var menu = await _menuService.GetByIdAsync(active.Menu.Id);
        if (menu == null) return;

        var today = DateTime.UtcNow.Date;
        var todayStr = today.DayOfWeek.ToString().ToUpper();

        foreach (var mi in menu.Items.Where(i => string.Equals(i.DayOfWeek, todayStr, StringComparison.OrdinalIgnoreCase) || i.DayOfWeek.ToUpper().Contains(todayStr.Substring(0, 3))))
        {
            var dlReq = new CreateDailyLogRequest { LogDate = DateOnly.FromDateTime(today), MealType = mi.MealType };
            var dl = await _context.DailyLogs.FirstOrDefaultAsync(d => !d.IsDeleted && d.UserId == userId && d.LogDate == dlReq.LogDate && d.MealType == dlReq.MealType);
            if (dl == null)
            {
                dl = new DailyLog { UserId = userId, LogDate = dlReq.LogDate, MealType = dlReq.MealType, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsDeleted = false };
                _context.DailyLogs.Add(dl);
                await _context.SaveChangesAsync();
            }

            // add menu item as log item
            var li = new LogItem
            {
                DailyLogId = dl.Id,
                FoodId = mi.FoodId,
                Quantity = mi.Quantity,
                TimeSlot = mi.MealType,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _context.LogItems.Add(li);
        }

        await _context.SaveChangesAsync();

        // Recalculate totals for today user's logs
        var dailyIds = await _context.DailyLogs.Where(d => !d.IsDeleted && d.UserId == userId && d.LogDate == DateOnly.FromDateTime(today)).Select(d => d.Id).ToListAsync();
        foreach (var id in dailyIds) await RecalculateTotalsAsync(id);
    }

    private async Task RecalculateTotalsAsync(long dailyLogId)
    {
        var items = await _context.LogItems.Where(li => !li.IsDeleted && li.DailyLogId == dailyLogId).Include(li => li.Food).ToListAsync();
        var calories = 0;
        var protein = 0m;
        var carbs = 0m;
        var fat = 0m;

        foreach (var it in items)
        {
            if (it.Food != null)
            {
                calories += (int)Math.Round(it.Food.Calories * (double)it.Quantity);
                protein += (it.Food.Protein ?? 0m) * it.Quantity;
                carbs += (it.Food.Carbs ?? 0m) * it.Quantity;
                fat += (it.Food.Fat ?? 0m) * it.Quantity;
            }
        }

        var dl = await _context.DailyLogs.FirstOrDefaultAsync(d => d.Id == dailyLogId && !d.IsDeleted);
        if (dl == null) return;
        dl.TotalCalories = calories;
        dl.TotalProtein = (int)Math.Round(protein);
        dl.TotalCarbs = (int)Math.Round(carbs);
        dl.TotalFat = (int)Math.Round(fat);
        dl.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private DailyLogResponse MapToResponse(DailyLog d) => new DailyLogResponse
    {
        Id = d.Id,
        UserId = d.UserId,
        LogDate = d.LogDate,
        MealType = d.MealType,
        TotalCalories = d.TotalCalories,
        TotalProtein = d.TotalProtein,
        TotalCarbs = d.TotalCarbs,
        TotalFat = d.TotalFat,
        Items = d.LogItems?.Select(MapItemToResponse).ToList() ?? new List<LogItemResponse>(),
        CreatedAt = d.CreatedAt,
        UpdatedAt = d.UpdatedAt
    };

    private LogItemResponse MapItemToResponse(LogItem li) => new LogItemResponse
    {
        Id = li.Id,
        DailyLogId = li.DailyLogId,
        FoodId = li.FoodId,
        FoodName = li.Food?.Name ?? string.Empty,
        Quantity = li.Quantity,
        TimeSlot = li.TimeSlot,
        FoodCalories = li.Food?.Calories ?? 0,
        CreatedAt = li.CreatedAt,
        UpdatedAt = li.UpdatedAt
    };
}

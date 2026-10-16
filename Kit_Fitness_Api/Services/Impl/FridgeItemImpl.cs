using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.FridgeItem;
using Kit_Fitness_Api.DTOs.Res.FridgeItem;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class FridgeItemImpl : IFridgeItemService
{
    private readonly KitFitnessContext _context;

    public FridgeItemImpl(KitFitnessContext context)
    {
        _context = context;
    }

    public async Task<List<FridgeItemResponse>> GetAllAsync(long userId, string? storageType = null)
    {
        var query = _context.FridgeItems.AsNoTracking()
            .Where(f => !f.IsDeleted && f.UserId == userId);

        if (!string.IsNullOrWhiteSpace(storageType))
            query = query.Where(f => f.StorageType == storageType);

        var items = await query.OrderBy(f => f.Id).ToListAsync();

        return items.Select(MapToResponse).ToList();
    }

    public async Task<FridgeItemResponse?> GetByIdAsync(long id, long userId)
    {
        var f = await _context.FridgeItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && x.UserId == userId);
        if (f == null) return null;
        return MapToResponse(f);
    }

    public async Task<FridgeItemResponse> CreateAsync(CreateFridgeItemRequest req, long userId)
    {
        var fi = new FridgeItem
        {
            UserId = userId,
            FoodId = req.FoodId,
            Quantity = req.Quantity,
            ExpiryDate = req.ExpiryDate,
            StorageType = string.IsNullOrWhiteSpace(req.StorageType) ? "CHILL" : req.StorageType,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.FridgeItems.Add(fi);
        await _context.SaveChangesAsync();

        await _context.Entry(fi).Reference(x => x.Food).LoadAsync();

        return MapToResponse(fi);
    }

    public async Task<FridgeItemResponse?> UpdateAsync(long id, UpdateFridgeItemRequest req, long userId)
    {
        var fi = await _context.FridgeItems.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && x.UserId == userId);
        if (fi == null) return null;

        if (req.Quantity.HasValue) fi.Quantity = req.Quantity.Value;
        if (req.ExpiryDate.HasValue) fi.ExpiryDate = req.ExpiryDate.Value;
        if (!string.IsNullOrWhiteSpace(req.StorageType)) fi.StorageType = req.StorageType!;

        fi.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        await _context.Entry(fi).Reference(x => x.Food).LoadAsync();

        return MapToResponse(fi);
    }

    public async Task<bool> DeleteAsync(long id, long userId)
    {
        var fi = await _context.FridgeItems.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted && x.UserId == userId);
        if (fi == null) return false;
        fi.IsDeleted = true;
        fi.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<FridgeItemResponse>> GetExpiringAsync(long userId, int daysThreshold = 3)
    {
        var upper = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(daysThreshold));
        var items = await _context.FridgeItems.AsNoTracking()
            .Where(f => !f.IsDeleted && f.UserId == userId && f.ExpiryDate.HasValue && f.ExpiryDate.Value <= upper)
            .OrderBy(f => f.ExpiryDate)
            .ToListAsync();

        return items.Select(MapToResponse).ToList();
    }

    private FridgeItemResponse MapToResponse(FridgeItem f) => new FridgeItemResponse
    {
        Id = f.Id,
        UserId = f.UserId,
        FoodId = f.FoodId,
        FoodName = f.Food?.Name,
        Quantity = f.Quantity,
        ExpiryDate = f.ExpiryDate,
        StorageType = f.StorageType,
        LastNotifiedAt = f.LastNotifiedAt,
        CreatedAt = f.CreatedAt,
        UpdatedAt = f.UpdatedAt
    };
}

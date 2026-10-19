using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.Menu;
using Kit_Fitness_Api.DTOs.Res.Menu;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class MenuImpl : IMenuService
{
    private readonly KitFitnessContext _context;

    public MenuImpl(KitFitnessContext context)
    {
        _context = context;
    }

    public async Task<Kit_Fitness_Api.DTOs.Res.PagedResult<MenuSummaryResponse>> GetMenusAsync(long? afterId, int limit, string? category, string? search, string? source, long? userId)
    {
        if (limit < 1) limit = 20;

        var q = _context.Menus.AsNoTracking().Where(m => !m.IsDeleted);

        if (!string.IsNullOrWhiteSpace(category))
            q = q.Where(m => m.Category == category);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(m => m.Title.Contains(search) || (m.Description ?? "").Contains(search));

        if (!string.IsNullOrWhiteSpace(source))
        {
            var s = source.Trim().ToLowerInvariant();
            if (s == "system") q = q.Where(m => m.IsSystem);
            else if (s == "user") q = q.Where(m => !m.IsSystem);
            else if (s == "mine" && userId.HasValue) q = q.Where(m => m.CreatedByUserId == userId.Value);
        }

        if (afterId.HasValue)
        {
            q = q.Where(m => m.Id > afterId.Value);
        }

        var fetched = await q.OrderBy(m => m.Id)
            .Take(limit + 1)
            .ToListAsync();

        var hasMore = fetched.Count > limit;
        var pageItems = hasMore ? fetched.Take(limit).ToList() : fetched;

        var items = pageItems.Select(m => new MenuSummaryResponse
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            Category = m.Category,
            TargetCalories = m.TargetCalories,
            ImageUrl = m.ImageUrl,
            IsSystem = m.IsSystem,
            CreatedByUserId = m.CreatedByUserId,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt
        }).ToList();

        long? nextId = null;
        if (hasMore && items.Any())
            nextId = items.Last().Id;

        return new Kit_Fitness_Api.DTOs.Res.PagedResult<MenuSummaryResponse>
        {
            Limit = limit,
            HasMore = hasMore,
            NextId = nextId,
            Items = items
        };
    }

    public async Task<MenuDetailResponse?> GetByIdAsync(long id)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuItems)
            .ThenInclude(mi => mi.Food)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
        if (menu == null) return null;

        return ToDetail(menu);
    }

    public async Task<MenuDetailResponse> CreateAsync(CreateMenuRequest req, long? userId)
    {
        var menu = new Menu
        {
            Title = req.Title,
            Description = req.Description,
            Category = req.Category,
            TargetCalories = req.TargetCalories,
            ImageUrl = req.ImageUrl,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };



        _context.Menus.Add(menu);
        await _context.SaveChangesAsync();

        // reload with food
        var created = await _context.Menus.Include(m => m.MenuItems).ThenInclude(mi => mi.Food)
            .FirstOrDefaultAsync(m => m.Id == menu.Id);

        return ToDetail(created!);
    }

    public async Task<MenuDetailResponse?> UpdateAsync(long id, UpdateMenuRequest req, long? userId)
    {
        var menu = await _context.Menus.Include(m => m.MenuItems).FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
        if (menu == null) return null;

        menu.Title = req.Title ?? menu.Title;
        menu.Description = req.Description ?? menu.Description;
        menu.Category = req.Category ?? menu.Category;
        menu.TargetCalories = req.TargetCalories ?? menu.TargetCalories;
        menu.ImageUrl = req.ImageUrl ?? menu.ImageUrl;
        menu.IsSystem = req.IsSystem ?? menu.IsSystem;
        menu.UpdatedAt = DateTime.UtcNow;

        if (req.Items != null)
        {
            // remove existing items
            _context.MenuItems.RemoveRange(menu.MenuItems);
            menu.MenuItems.Clear();
            foreach (var it in req.Items)
            {
                menu.MenuItems.Add(new MenuItem
                {
                    DayOfWeek = it.DayOfWeek,
                    MealType = it.MealType,
                    FoodId = it.FoodId,
                    Quantity = it.Quantity
                });
            }
        }

        _context.Menus.Update(menu);
        await _context.SaveChangesAsync();

        var updated = await _context.Menus.Include(m => m.MenuItems).ThenInclude(mi => mi.Food)
            .FirstOrDefaultAsync(m => m.Id == menu.Id);

        return ToDetail(updated!);
    }

    public async Task<bool> DeleteAsync(long id, long? userId)
    {
        var menu = await _context.Menus.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
        if (menu == null) return false;

        menu.IsDeleted = true;
        menu.UpdatedAt = DateTime.UtcNow;
        _context.Menus.Update(menu);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<string>> GetCategoriesAsync()
    {
        var cats = await _context.Menus
            .Where(m => !m.IsDeleted && !string.IsNullOrWhiteSpace(m.Category))
            .Select(m => m.Category!.Trim())
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        return cats;
    }

    private static MenuDetailResponse ToDetail(Menu m)
    {
        return new MenuDetailResponse
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            Category = m.Category,
            TargetCalories = m.TargetCalories,
            ImageUrl = m.ImageUrl,
            IsSystem = m.IsSystem,
            CreatedByUserId = m.CreatedByUserId,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt,
            Items = m.MenuItems.Select(mi => new MenuItemResponse
            {
                Id = mi.Id,
                DayOfWeek = mi.DayOfWeek,
                MealType = mi.MealType,
                FoodId = mi.FoodId,
                FoodName = mi.Food?.Name ?? string.Empty,
                Quantity = mi.Quantity
            }).ToList()
        };
    }
}

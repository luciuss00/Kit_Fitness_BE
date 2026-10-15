using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Res.UserActiveMenu;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class UserActiveMenuImpl : IUserActiveMenuService
{
    private readonly KitFitnessContext _context;

    public UserActiveMenuImpl(KitFitnessContext context)
    {
        _context = context;
    }

    public async Task<UserActiveMenuResponse> ActivateAsync(long userId, long menuId)
    {
        var actives = await _context.UserActiveMenus.Where(u => u.UserId == userId && u.IsActive).ToListAsync();
        foreach (var a in actives)
        {
            a.IsActive = false;
            _context.UserActiveMenus.Update(a);
        }

        var newActive = new UserActiveMenu
        {
            UserId = userId,
            MenuId = menuId,
            IsActive = true,
            StartDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserActiveMenus.Add(newActive);
        await _context.SaveChangesAsync();

        var loaded = await _context.UserActiveMenus.Include(u => u.Menu).ThenInclude(m => m.MenuItems).ThenInclude(mi => mi.Food)
            .FirstOrDefaultAsync(u => u.Id == newActive.Id);

        return ToResponse(loaded!);
    }

    public async Task<UserActiveMenuResponse?> GetCurrentAsync(long userId)
    {
        var cur = await _context.UserActiveMenus
            .Include(u => u.Menu).ThenInclude(m => m.MenuItems).ThenInclude(mi => mi.Food)
            .Where(u => u.UserId == userId && u.IsActive)
            .OrderByDescending(u => u.StartDate)
            .FirstOrDefaultAsync();

        if (cur == null) return null;
        return ToResponse(cur);
    }

    public async Task<bool> DeactivateAsync(long userId)
    {
        var cur = await _context.UserActiveMenus.Where(u => u.UserId == userId && u.IsActive).ToListAsync();
        if (!cur.Any()) return false;
        foreach (var a in cur)
        {
            a.IsActive = false;
            _context.UserActiveMenus.Update(a);
        }
        await _context.SaveChangesAsync();
        return true;
    }

    private static UserActiveMenuResponse ToResponse(UserActiveMenu u)
    {
        var menu = u.Menu;
        var menuDto = new DTOs.Res.Menu.MenuDetailResponse
        {
            Id = menu.Id,
            Title = menu.Title,
            Description = menu.Description,
            Category = menu.Category,
            TargetCalories = menu.TargetCalories,
            ImageUrl = menu.ImageUrl,
            IsSystem = menu.IsSystem,
            CreatedByUserId = menu.CreatedByUserId,
            CreatedAt = menu.CreatedAt,
            UpdatedAt = menu.UpdatedAt,
            Items = menu.MenuItems.Select(mi => new DTOs.Res.Menu.MenuItemResponse
            {
                Id = mi.Id,
                DayOfWeek = mi.DayOfWeek,
                MealType = mi.MealType,
                FoodId = mi.FoodId,
                FoodName = mi.Food?.Name ?? string.Empty,
                Quantity = mi.Quantity
            }).ToList()
        };

        return new UserActiveMenuResponse
        {
            Id = u.Id,
            IsActive = u.IsActive,
            StartDate = u.StartDate,
            Menu = menuDto
        };
    }
}

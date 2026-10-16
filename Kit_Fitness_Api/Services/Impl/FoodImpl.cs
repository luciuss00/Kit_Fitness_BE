using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.DTOs.Req.Food;
using Kit_Fitness_Api.DTOs.Res;
using Kit_Fitness_Api.DTOs.Res.Food;
using Kit_Fitness_Api.Models;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace Kit_Fitness_Api.Services.Impl;

public class FoodImpl : IFoodService
{
    private readonly KitFitnessContext _context;
    private readonly JwtTokenProvider _jwtProvider;

    public FoodImpl(KitFitnessContext context, JwtTokenProvider jwtProvider)
    {
        _context = context;
        _jwtProvider = jwtProvider;
    }

    public async Task<PagedResult<FoodResponse>> GetFoodsAsync(long? afterId, int limit, string? q, string? type)
    {
        if (limit < 1) limit = 20;

        var query = _context.Foods.AsNoTracking().Where(f => !f.IsDeleted);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(f => f.Name.Contains(q));
        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(f => f.Type == type);

        if (afterId.HasValue)
        {
            query = query.Where(f => f.Id > afterId.Value);
        }

        var fetched = await query.OrderBy(f => f.Id)
            .Take(limit + 1)
            .ToListAsync();

        var hasMore = fetched.Count > limit;
        var pageItems = hasMore ? fetched.Take(limit).ToList() : fetched;

        var items = pageItems.Select(f => new FoodResponse
        {
            Id = f.Id,
            Name = f.Name,
            Unit = f.Unit,
            Fat = f.Fat,
            Carbs = f.Carbs,
            Protein = f.Protein,
            Calories = f.Calories,
            TrafficLight = f.TrafficLight,
            IsCustom = f.IsCustom,
            Type = f.Type,
            CreatedAt = f.CreatedAt,
            UpdatedAt = f.UpdatedAt
        }).ToList();

        long? nextId = null;
        if (hasMore && items.Any())
            nextId = items.Last().Id;

        return new PagedResult<FoodResponse>
        {
            Limit = limit,
            HasMore = hasMore,
            NextId = nextId,
            Items = items
        };
    }

    public async Task<FoodResponse?> GetByIdAsync(long id)
    {
        var f = await _context.Foods.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (f == null) return null;

        return new FoodResponse
        {
            Id = f.Id,
            Name = f.Name,
            Unit = f.Unit,
            Fat = f.Fat,
            Carbs = f.Carbs,
            Protein = f.Protein,
            Calories = f.Calories,
            TrafficLight = f.TrafficLight,
            IsCustom = f.IsCustom,
            Type = f.Type,
            CreatedAt = f.CreatedAt,
            UpdatedAt = f.UpdatedAt
        };
    }

    public async Task<FoodResponse> CreateAsync(CreateFoodRequest req, long? userId, bool isAdmin)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        int dailyTargetCalories = 2000;
        if (user != null && user.TargetCalories > 0)
        {
            dailyTargetCalories = user.TargetCalories.Value;
        }
        string calculatedTrafficLight = CalculateTrafficLight(req.Calories, dailyTargetCalories);

        var food = new Food
        {
            Name = req.Name,
            Unit = string.IsNullOrWhiteSpace(req.Unit) ? "g" : req.Unit,
            Fat = req.Fat,
            Carbs = req.Carbs,
            Protein = req.Protein,
            Calories = req.Calories,
            TrafficLight = calculatedTrafficLight,
            IsCustom = req.IsCustom,
            Type = req.Type,
            CreateByAdminId = isAdmin ? userId : null
        };

        _context.Foods.Add(food);
        await _context.SaveChangesAsync();

        return MapToResponse(food);
    }

    public async Task<FoodResponse?> UpdateAsync(long id, UpdateFoodRequest req, long? userId, bool isAdmin)
    {
        var food = await _context.Foods.FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted);
        if (food == null) return null;

        if (!food.IsCustom && !isAdmin)
            return null;

        if (!string.IsNullOrWhiteSpace(req.Name)) food.Name = req.Name;
        if (!string.IsNullOrWhiteSpace(req.Unit)) food.Unit = req.Unit;
        if (req.Fat.HasValue) food.Fat = req.Fat.Value;
        if (req.Carbs.HasValue) food.Carbs = req.Carbs.Value;
        if (req.Protein.HasValue) food.Protein = req.Protein.Value;

        if (req.Calories.HasValue)
        {
            food.Calories = req.Calories.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
            int dailyTargetCalories = 2000;
            if (user != null && user.TargetCalories > 0)
            {
                dailyTargetCalories = user.TargetCalories.Value;
            }

            food.TrafficLight = CalculateTrafficLight(food.Calories, dailyTargetCalories);
        }

        if (req.Type != null) food.Type = req.Type;

        food.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToResponse(food);
    }

    public async Task<bool> DeleteAsync(long id, long? userId, bool isAdmin)
    {
        var food = await _context.Foods.FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted);
        if (food == null) return false;
        if (!food.IsCustom && !isAdmin) return false;

        food.IsDeleted = true;
        food.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
    private string CalculateTrafficLight(double foodCalories, int targetCalories)
    {
        double ratio = foodCalories / targetCalories;

        if (ratio <= 0.10)
        {
            return "GREEN";
        }
        else if (ratio <= 0.25)
        {
            return "YELLOW";
        }
        else
        {
            return "RED";
        }
    }
    private FoodResponse MapToResponse(Food f) => new FoodResponse
    {
        Id = f.Id,
        Name = f.Name,
        Unit = f.Unit,
        Fat = f.Fat,
        Carbs = f.Carbs,
        Protein = f.Protein,
        Calories = f.Calories,
        TrafficLight = f.TrafficLight,
        IsCustom = f.IsCustom,
        Type = f.Type,
        CreatedAt = f.CreatedAt,
        UpdatedAt = f.UpdatedAt
    };

}

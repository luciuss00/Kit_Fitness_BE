using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.Security;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<KitFitnessContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<JwtTokenProvider>();
// Đăng ký IHttpContextAccessor
builder.Services.AddHttpContextAccessor();
// Register auth service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IAuthService, Kit_Fitness_Api.Services.Impl.AuthImpl>();
// Register user service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IUserService, Kit_Fitness_Api.Services.Impl.UserImpl>();
// Register menu service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IMenuService, Kit_Fitness_Api.Services.Impl.MenuImpl>();
// Register food service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IFoodService, Kit_Fitness_Api.Services.Impl.FoodImpl>();
// Register user active menu service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IUserActiveMenuService, Kit_Fitness_Api.Services.Impl.UserActiveMenuImpl>();

// Register fridge item service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IFridgeItemService, Kit_Fitness_Api.Services.Impl.FridgeItemImpl>();

// Register daily log service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IDailyLogService, Kit_Fitness_Api.Services.Impl.DailyLogImpl>();

// Register water log service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IWaterLogService, Kit_Fitness_Api.Services.Impl.WaterLogImpl>();
// Register weight log service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IWeightLogService, Kit_Fitness_Api.Services.Impl.WeightLogImpl>();
// Register workout log service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IWorkoutLogService, Kit_Fitness_Api.Services.Impl.WorkoutLogImpl>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<JwtAuthenticationFilter>();
});
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

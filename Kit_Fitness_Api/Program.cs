using Kit_Fitness_Api.Data;
using Kit_Fitness_Api.Security;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<KitFitnessContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register JWT services
builder.Services.AddSingleton<JwtTokenProvider>();

// Register auth service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IAuthService, Kit_Fitness_Api.Services.Impl.AuthImpl>();
// Register user service
builder.Services.AddScoped<Kit_Fitness_Api.Services.IService.IUserService, Kit_Fitness_Api.Services.Impl.UserImpl>();

// Add controllers and register global JWT authentication filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<JwtAuthenticationFilter>();
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

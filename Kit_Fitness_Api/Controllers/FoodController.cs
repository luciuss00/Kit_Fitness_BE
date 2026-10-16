using Kit_Fitness_Api.DTOs.Req.Food;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class FoodController : ControllerBase
{
    private readonly IFoodService _foodService;
    private readonly JwtTokenProvider _jwtProvider;

    public FoodController(IFoodService foodService, JwtTokenProvider jwtProvider)
    {
        _foodService = foodService;
        _jwtProvider = jwtProvider;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long? afterId = null, [FromQuery] int limit = 20, [FromQuery] string? q = null, [FromQuery] string? type = null)
    {
        var result = await _foodService.GetFoodsAsync(afterId, limit, q, type);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(long id)
    {
        var res = await _foodService.GetByIdAsync(id);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFoodRequest request)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var isAdmin = IsCallerAdmin();
        var created = await _foodService.CreateAsync(request, userId.Value, isAdmin);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateFoodRequest request)
    {
        var existingFood = await _foodService.GetByIdAsync(id);
        if (existingFood == null)
            return NotFound(new { message = "Không tìm thấy món ăn với ID này" });

        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var isAdmin = IsCallerAdmin();
        var updated = await _foodService.UpdateAsync(id, request, userId.Value, isAdmin);
        if (updated == null) return Forbid();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var existingFood = await _foodService.GetByIdAsync(id);
        if (existingFood == null)
            return NotFound(new { message = "Không tìm thấy món ăn" });

        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var isAdmin = IsCallerAdmin();
        var ok = await _foodService.DeleteAsync(id, userId.Value, isAdmin);
        if (!ok) return Forbid();
        return Ok("Xóa thành công");
    }

    private bool IsCallerAdmin()
    {
        if (HttpContext?.User == null) return false;
        var role = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
                   ?? HttpContext.User.FindFirst("role")?.Value;
        if (string.IsNullOrWhiteSpace(role)) return false;
        return role.ToUpperInvariant() == "ADMIN";
    }
}

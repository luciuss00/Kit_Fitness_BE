using Kit_Fitness_Api.DTOs.Req.Menu;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly JwtTokenProvider _jwtProvider;

    public MenuController(IMenuService menuService, JwtTokenProvider jwtProvider)
    {
        _menuService = menuService;
        _jwtProvider = jwtProvider;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var list = await _menuService.GetCategoriesAsync();
        return Ok(list);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long? afterId = null, [FromQuery] int limit = 20, [FromQuery] string? category = null, [FromQuery] string? q = null, [FromQuery] string? source = null)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var list = await _menuService.GetMenusAsync(afterId, limit, category, q, source, userId.Value);
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(long id)
    {
        var menu = await _menuService.GetByIdAsync(id);
        if (menu == null) return NotFound();
        return Ok(menu);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMenuRequest request)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var created = await _menuService.CreateAsync(request, userId.Value);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateMenuRequest request)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var updated = await _menuService.UpdateAsync(id, request, userId.Value);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var ok = await _menuService.DeleteAsync(id, userId.Value);
        if (!ok) return NotFound();
        return Ok("Xóa thành công");
    }
}

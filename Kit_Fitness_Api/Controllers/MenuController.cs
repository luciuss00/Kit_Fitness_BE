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

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? category, [FromQuery] string? q, [FromQuery] string? source)
    {
        long? userId = null;
        if (HttpContext.User != null)
            userId = _jwtProvider.GetUserId(HttpContext.User);

        var list = await _menuService.GetMenusAsync(category, q, source, userId);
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
        long? userId = null;
        if (HttpContext.User != null)
            userId = _jwtProvider.GetUserId(HttpContext.User);

        var created = await _menuService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateMenuRequest request)
    {
        long? userId = null;
        if (HttpContext.User != null)
            userId = _jwtProvider.GetUserId(HttpContext.User);

        var updated = await _menuService.UpdateAsync(id, request, userId);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        long? userId = null;
        if (HttpContext.User != null)
            userId = _jwtProvider.GetUserId(HttpContext.User);

        var ok = await _menuService.DeleteAsync(id, userId);
        if (!ok) return NotFound();
        return Ok("Xóa thành công");
    }
}

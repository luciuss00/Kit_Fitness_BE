using Kit_Fitness_Api.DTOs.Req.UserActiveMenu;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/user-active-menu")]
public class UserActiveMenuController : ControllerBase
{
    private readonly IUserActiveMenuService _service;
    private readonly JwtTokenProvider _jwtProvider;

    public UserActiveMenuController(IUserActiveMenuService service, JwtTokenProvider jwtProvider)
    {
        _service = service;
        _jwtProvider = jwtProvider;
    }

    [HttpPost]
    public async Task<IActionResult> Activate([FromBody] ActivateUserMenuRequest req)
    {
        var userId = _jwtProvider.GetUserId(HttpContext.User);
        if (userId == null) return Unauthorized();

        var res = await _service.ActivateAsync(userId.Value, req.MenuId);
        return Ok(res);
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent()
    {
        var userId = _jwtProvider.GetUserId(HttpContext.User);
        if (userId == null) return Unauthorized();

        var res = await _service.GetCurrentAsync(userId.Value);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpPut("deactivate")]
    public async Task<IActionResult> Deactivate()
    {
        var userId = _jwtProvider.GetUserId(HttpContext.User);
        if (userId == null) return Unauthorized();

        var ok = await _service.DeactivateAsync(userId.Value);
        if (!ok) return NotFound();
        return NoContent();
    }
}

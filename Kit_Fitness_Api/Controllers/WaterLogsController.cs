using Kit_Fitness_Api.DTOs.Req.WaterLog;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/water-logs")]
public class WaterLogsController : ControllerBase
{
    private readonly IWaterLogService _service;
    private readonly JwtTokenProvider _jwtProvider;

    public WaterLogsController(IWaterLogService service, JwtTokenProvider jwtProvider)
    {
        _service = service;
        _jwtProvider = jwtProvider;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? log_date, [FromQuery] DateTime? start_date, [FromQuery] DateTime? end_date)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        DateOnly? ld = log_date.HasValue ? DateOnly.FromDateTime(log_date.Value) : null;
        DateOnly? sd = start_date.HasValue ? DateOnly.FromDateTime(start_date.Value) : null;
        DateOnly? ed = end_date.HasValue ? DateOnly.FromDateTime(end_date.Value) : null;
        var res = await _service.GetWaterLogsAsync(userId.Value, ld, sd, ed);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddWaterLogRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.AddIntakeAsync(req, userId.Value);
        if (res == null) return BadRequest();
        return Ok(res);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateWaterLogRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.UpdateIntakeAsync(req, userId.Value);
        if (res == null) return BadRequest();
        return Ok(res);
    }

    [HttpPatch("goal")]
    public async Task<IActionResult> UpdateGoal([FromBody] UpdateWaterGoalRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.UpdateGoalAsync(req, userId.Value);
        if (res == null) return BadRequest();
        return Ok(res);
    }
}

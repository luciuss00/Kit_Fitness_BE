using Kit_Fitness_Api.DTOs.Req.WorkoutLog;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/workout-logs")]
public class WorkoutLogsController : ControllerBase
{
    private readonly IWorkoutLogService _service;
    private readonly JwtTokenProvider _jwtProvider;

    public WorkoutLogsController(IWorkoutLogService service, JwtTokenProvider jwtProvider)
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
        var res = await _service.GetWorkoutLogsAsync(userId.Value, ld, sd, ed);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddWorkoutLogRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.AddWorkoutLogAsync(req, userId.Value);
        if (res == null) return BadRequest();
        return Ok(res);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] long id, [FromBody] UpdateWorkoutLogRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.UpdateWorkoutLogAsync(id, req, userId.Value);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] long id)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var ok = await _service.DeleteWorkoutLogAsync(id, userId.Value);
        if (!ok) return NotFound();
        return Ok("Xóa thành công");
    }

    [HttpGet("summary")]
    public async Task<IActionResult> Summary([FromQuery] string? period, [FromQuery] DateTime? date)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        DateOnly? d = date.HasValue ? DateOnly.FromDateTime(date.Value) : null;
        var res = await _service.GetSummaryAsync(userId.Value, period ?? "day", d);
        return Ok(res);
    }
}

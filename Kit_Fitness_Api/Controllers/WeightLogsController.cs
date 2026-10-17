using Kit_Fitness_Api.DTOs.Req.WeightLog;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/weight-logs")]
public class WeightLogsController : ControllerBase
{
    private readonly IWeightLogService _service;
    private readonly JwtTokenProvider _jwtProvider;

    public WeightLogsController(IWeightLogService service, JwtTokenProvider jwtProvider)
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
        var res = await _service.GetWeightLogsAsync(userId.Value, ld, sd, ed);
        return Ok(res);
    }

    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest()
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.GetLatestWeightLogAsync(userId.Value);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddWeightLogRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.AddWeightLogAsync(req, userId.Value);
        if (res == null) return BadRequest();
        return Ok(res);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] long id, [FromBody] UpdateWeightLogRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.UpdateWeightLogAsync(id, req, userId.Value);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] long id)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var ok = await _service.DeleteWeightLogAsync(id, userId.Value);
        if (!ok) return NotFound();
        return Ok("Xóa thành công");
    }
}

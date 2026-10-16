using Kit_Fitness_Api.DTOs.Req.DailyLog;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/daily-logs")]
public class DailyLogsController : ControllerBase
{
    private readonly IDailyLogService _service;
    private readonly JwtTokenProvider _jwtProvider;

    public DailyLogsController(IDailyLogService service, JwtTokenProvider jwtProvider)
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
        var res = await _service.GetDailyLogsAsync(userId.Value, ld, sd, ed);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDailyLogRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.CreateOrGetAsync(req, userId.Value);
        return Ok(res);
    }

    [HttpGet("{dailyLogId}/items")]
    public async Task<IActionResult> GetItems(long dailyLogId)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.GetItemsAsync(dailyLogId, userId.Value);
        return Ok(res);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddLogItemRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.AddItemAsync(req, userId.Value);
        if (res == null) return BadRequest();
        return Ok(res);
    }

    [HttpPut("items/{itemId}")]
    public async Task<IActionResult> UpdateItem(long itemId, [FromBody] UpdateLogItemRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var res = await _service.UpdateItemAsync(itemId, req, userId.Value);
        if (res == null) return NotFound();
        return Ok(res);
    }

    [HttpDelete("items/{itemId}")]
    public async Task<IActionResult> DeleteItem(long itemId)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var ok = await _service.DeleteItemAsync(itemId, userId.Value);
        if (!ok) return NotFound();
        return Ok("Xóa thành công");
    }

    [HttpPost("sync-menu")]
    public async Task<IActionResult> SyncMenu()
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        await _service.SyncMenuAsync(userId.Value);
        return Ok();
    }
}

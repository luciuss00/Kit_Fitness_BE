using Kit_Fitness_Api.DTOs.Req.FridgeItem;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers;

[ApiController]
[Route("api/v1/fridge-items")]
public class FridgeItemsController : ControllerBase
{
    private readonly IFridgeItemService _fridgeService;
    private readonly JwtTokenProvider _jwtProvider;

    public FridgeItemsController(IFridgeItemService fridgeService, JwtTokenProvider jwtProvider)
    {
        _fridgeService = fridgeService;
        _jwtProvider = jwtProvider;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? storageType = null)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var items = await _fridgeService.GetAllAsync(userId.Value, storageType);
        return Ok(items);
    }

    [HttpGet("expiring")]
    public async Task<IActionResult> GetExpiring([FromQuery] int days = 3)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var items = await _fridgeService.GetExpiringAsync(userId.Value, days);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFridgeItemRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var created = await _fridgeService.CreateAsync(req, userId.Value);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateFridgeItemRequest req)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var existing = await _fridgeService.GetByIdAsync(id, userId.Value);
        if (existing == null) return NotFound(new { message = "Không tìm thấy thực phẩm này" });

        var updated = await _fridgeService.UpdateAsync(id, req, userId.Value);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        var userId = _jwtProvider.GetUserId(User);
        if (userId == null) return Unauthorized(new { message = "Unauthorized" });

        var existing = await _fridgeService.GetByIdAsync(id, userId.Value);
        if (existing == null) return NotFound(new { message = "Không tìm thấy thực phẩm này" });

        var ok = await _fridgeService.DeleteAsync(id, userId.Value);
        if (!ok) return BadRequest(new { message = "Xóa không thành công" });
        return Ok(new { message = "Xóa thành công" });
    }
}

using Kit_Fitness_Api.DTOs.Req.User;
using Kit_Fitness_Api.Security;
using Kit_Fitness_Api.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Kit_Fitness_Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtTokenProvider _jwtProvider;
        public UserController(IUserService userService, JwtTokenProvider jwtProvider)
        {
            _userService = userService;
            _jwtProvider = jwtProvider;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = _jwtProvider.GetUserId(User);
            if (userId == null) return Unauthorized(new { message = "Unauthorized" });

            var user = await _userService.GetProfileAsync(userId.Value);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserUpdateRequest req)
        {
            var userId = _jwtProvider.GetUserId(User);
            if (userId == null) return Unauthorized(new { message = "Unauthorized" });

            var updated = await _userService.UpdateProfileAsync(userId.Value, req);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
    }
}


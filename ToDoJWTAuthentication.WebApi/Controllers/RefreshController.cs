using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoJWTAuthentication.Database.AppDbContextModels;
using ToDoJWTAuthentication.Domain.Models.AuthModels;
using ToDoJWTAuthentication.Domain.Services;

namespace ToDoJWTAuthentication.WebApi.Controllers
{
    [ApiController]
    [Route("refresh")]
    public class RefreshController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public RefreshController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponse>> Refresh([FromBody] RefreshRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequest("Refresh token is required");

            var record = await _tokenService.GetTokenRecordAsync(request.RefreshToken);
            if (record == null)
                return Unauthorized("Invalid refresh token");

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Username == record.Username);
            if (user == null)
                return Unauthorized("User not found");

            var result = await _tokenService.RefreshAsync(
                request.RefreshToken,
                user.UserId,
                user.Username,
                user.Role
            );

            if (result == null)
                return Unauthorized("Refresh failed");

            return Ok(result);
        }
    }
}

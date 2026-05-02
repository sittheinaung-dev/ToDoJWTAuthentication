using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ToDoJWTAuthentication.Database.AppDbContextModels;
using ToDoJWTAuthentication.Domain;
using ToDoJWTAuthentication.Domain.Models.AuthModels;
using ToDoJWTAuthentication.Domain.Services;

namespace ToDoJWTAuthentication.WebApi.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;
        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == request.Username);

            if (user == null)
                return Unauthorized("Invalid username or password");

            if (user.PasswordHash != request.Password)
                return Unauthorized("Invalid username or password");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, user.Role)
            };

            var tokens = await _tokenService.IssueTokenAsync(
                user.UserId,
                user.Username,
                user.Role,
                claims
            );

            return Ok(tokens);
        }
        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest(new { message = "RefreshToken is required" });

            var ok = await _tokenService.LogoutAsync(request.RefreshToken);
            if (!ok)
                return NotFound(new { message = "Refresh token not found" });

            return Ok(new { message = "Logged out" });
        }
    } 
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ToDoJWTAuthentication.Database.AppDbContextModels;

namespace ToDoJWTAuthentication.WebApi.Controllers
{
    [ApiController]
    [Route("api/todo")]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            // Get the user ID from the JWT claims (set in TokenService.CreateAccessToken)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("User ID not found in token");

            if (!int.TryParse(userIdClaim.Value, out int userId))
                return BadRequest("Invalid user ID in token");

            // Filter todos by the current user
            var todos = await _context.TodoItems
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return Ok(todos);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTodos()
        {
            // Only users with the "Admin" role can see all todos from all users
            var todos = await _context.TodoItems.ToListAsync();
            return Ok(todos);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateTodo([FromBody] string title)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized();

            var todo = new TodoItem
            {
                Title = title,
                UserId = userId,
                IsDone = false
            };

            _context.TodoItems.Add(todo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodos), new { id = todo.TodoId }, todo);
        }
    }
}

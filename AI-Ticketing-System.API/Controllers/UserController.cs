using AI_Ticketing_System.Core.DTOs;
using AI_Ticketing_System.Core.Entities;
using AI_Ticketing_System.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//JWT
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace AI_Ticketing_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AIAppDbContext _context;
        private readonly IConfiguration _config;

        public UserController(AIAppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // Register
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "Email already exists." });

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                Role = dto.Role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { message = "User registered successfully." });
        }

        // Login
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid credentials" });

            return Ok(new
            {
                message = $"Welcome {user.Name}",
                role = user.Role.ToString(),
                userId = user.Id   // ✅ ADD THIS
            });
        }

       

        
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard(int userId)
        {
            //var userId=int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var tickets = await _context.Tickets
                .Include(t => t.AssignedEmployee)
                .Where(t => t.UserId == userId)
                .Select(t => new
                {
                    t.Id,
                    t.Description,
                    t.Category,
                    t.Priority,
                    Status = t.Status.ToString(), // Convert enum to string
                    Engineer = t.AssignedEmployee != null ? t.AssignedEmployee.Name : "Not Assigned",
                    t.CreatedDate,
                    t.ResolvedDate,
                    t.ExpiryDate
                })
                .ToListAsync();

            // Also return user role as string
            var user = await _context.Users.FindAsync(userId);
            var role = user != null ? user.Role.ToString() : "Unknown";

            return Ok(new
            {
                UserId = userId,
                UserName = user?.Name,
                Role = role,
                Tickets = tickets
            });
        }
    }
}
using AI_Ticketing_System.Core.Entities;
using AI_Ticketing_System.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AI_Ticketing_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AIAppDbContext _context;

        public AdminController(AIAppDbContext context)
        {
            _context = context;
        }

        // GET: api/Admin/tickets
        [HttpGet("tickets")]
        public async Task<IActionResult> GetAllTickets(
            [FromQuery] TicketStatus? status = null,
            [FromQuery] string? category = null,
            [FromQuery] string? priority = null,
            [FromQuery] int? engineerId = null)
        {
            var query = _context.Tickets
                .Include(t => t.AssignedEmployee)
                .Include(t => t.User)
                .AsQueryable();

            if (status != null) query = query.Where(t => t.Status == status);
            if (!string.IsNullOrEmpty(category)) query = query.Where(t => t.Category == category);
            if (!string.IsNullOrEmpty(priority)) query = query.Where(t => t.Priority == priority);
            if (engineerId != null) query = query.Where(t => t.AssignedEmployeeId == engineerId);

            var tickets = await query
                .Select(t => new
                {
                    t.Id,
                    t.Description,
                    t.Category,
                    t.Priority,
                    Status = t.Status.ToString(),
                    Engineer = t.AssignedEmployee != null ? t.AssignedEmployee.Name : "Not Assigned",
                    User = t.User.Name,
                    t.CreatedDate,
                    t.ResolvedDate,
                    t.ExpiryDate,
                    t.IsExpired
                })
                .ToListAsync();

            return Ok(tickets);
        }

        // GET: api/Admin/users
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Select(u => new { u.Id, u.Name, u.Email, Role = u.Role.ToString() })
                .ToListAsync();
            return Ok(users);
        }

        // DELETE: api/Admin/users/{id}
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User not found." });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully." });
        }

        // GET: api/Admin/expired-tickets
        [HttpGet("expired-tickets")]
        public async Task<IActionResult> GetExpiredTickets()
        {
            var expiredTickets = await _context.Tickets
                .Include(t => t.User)
                .Include(t => t.AssignedEmployee)
                .Where(t => t.IsExpired)
                .Select(t => new
                {
                    t.Id,
                    t.Description,
                    t.Category,
                    t.Priority,
                    Status = t.Status.ToString(),
                    Engineer = t.AssignedEmployee != null ? t.AssignedEmployee.Name : "Not Assigned",
                    User = t.User.Name,
                    t.CreatedDate,
                    t.ExpiryDate
                })
                .ToListAsync();

            return Ok(expiredTickets);
        }

        // PUT: api/Admin/tickets/{id}/status
        [HttpPut("tickets/{id}/status")]
        public async Task<IActionResult> UpdateTicketStatus(int id, [FromQuery] string status)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return NotFound(new { message = "Ticket not found." });

            if (!Enum.TryParse<TicketStatus>(status, true, out var newStatus))
                return BadRequest(new { message = "Invalid status." });

            ticket.Status = newStatus;
            if (newStatus == TicketStatus.Resolved)
            {
                ticket.ResolvedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Ticket status updated successfully." });
        }
    }
}
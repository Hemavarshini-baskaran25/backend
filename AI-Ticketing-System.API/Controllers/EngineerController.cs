using AI_Ticketing_System.Core.Entities;
using AI_Ticketing_System.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AI_Ticketing_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngineerController : ControllerBase
    {
        private readonly AIAppDbContext _context;

        public EngineerController(AIAppDbContext context)
        {
            _context = context;
        }

        // GET: api/Engineer/dashboard/{engineerId}
        [HttpGet("dashboard/{engineerId}")]
        public async Task<IActionResult> GetDashboard(int engineerId)
        {
            var tickets = await _context.Tickets
                .Include(t => t.User)
                .Where(t => t.AssignedEmployeeId == engineerId)
                .Select(t => new
                {
                    t.Id,
                    t.Description,
                    t.Category,
                    t.Priority,
                    Status = t.Status.ToString(),
                    User = t.User.Name,
                    t.CreatedDate,
                    t.ResolvedDate,
                    t.ExpiryDate
                })
                .ToListAsync();

            var engineer = await _context.Engineers.FindAsync(engineerId);
            if (engineer == null)
                return NotFound(new { message = "Engineer not found." });

            return Ok(new
            {
                EngineerId = engineerId,
                EngineerName = engineer.Name,
                Tickets = tickets
            });
        }

        // PUT: api/Engineer/tickets/{id}/status
        [HttpPut("tickets/{id}/status")]
        public async Task<IActionResult> UpdateTicketStatus(int id, [FromQuery] string status)
        {
            var ticket = await _context.Tickets
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);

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

        // GET: api/Engineer/{id}/tickets
        [HttpGet("{id}/tickets")]
        public async Task<IActionResult> GetAssignedTickets(int id)
        {
            var tickets = await _context.Tickets
                .Include(t => t.User)
                .Where(t => t.AssignedEmployeeId == id)
                .Select(t => new
                {
                    t.Id,
                    t.Description,
                    t.Category,
                    t.Priority,
                    Status = t.Status.ToString(),
                    User = t.User.Name,
                    t.CreatedDate,
                    t.ResolvedDate,
                    t.ExpiryDate
                })
                .ToListAsync();

            return Ok(tickets);
        }
    }
}
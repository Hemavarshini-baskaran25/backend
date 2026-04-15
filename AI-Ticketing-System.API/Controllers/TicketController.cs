using AI_Ticketing_System.Core.DTOs;
using AI_Ticketing_System.Core.DTOs.AI_Ticketing_System.Core.DTOs;
using AI_Ticketing_System.Core.Entities;
using AI_Ticketing_System.Infrastructure.Data;
using AI_Ticketing_System.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AI_Ticketing_System.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly AIAppDbContext _context;
        private readonly EmailService _emailService;

        public TicketController(AIAppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // ✅ CREATE TICKET
        [HttpPost]
        public async Task<IActionResult> CreateTicket(int userId, TicketCreateDto dto)
        {
            // 🔍 Get user
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return BadRequest(new { message = "User not found." });

            // 🔍 Category & Priority
            string category = dto.Category ?? "Software";
            category = category?.Trim();

            string priority = dto.Description.Contains("urgent", StringComparison.OrdinalIgnoreCase)
                ? "High"
                : "Medium";

            // 🔥 FIXED ENGINEER MATCHING (NO ERROR)
            var engineer = await _context.Engineers
                .Where(e => e.IsAvailable &&
                            e.Role.ToString().ToLower() == category.ToLower())
                .FirstOrDefaultAsync();

            if (engineer == null)
                return BadRequest(new { message = "No available engineer." });

            // 🎫 Create Ticket
            var ticket = new Ticket
            {
                Description = dto.Description,
                Category = category,
                Priority = priority,
                Status = TicketStatus.Open,
                AssignedEmployeeId = engineer.Id,
                UserId = userId,
                CreatedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(2)
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            // 📧 Send Email
            await _emailService.SendEmail(
                user.Email,
                "Ticket Created",
                $"Hello {user.Name}, your ticket '{ticket.Description}' has been created and assigned to {engineer.Name}."
            );

            return Ok(new
            {
                message = "Ticket created successfully",
                assignedEngineer = engineer.Name
            });
        }

        // ✅ UPDATE STATUS (RESOLVED MAIL)
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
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

                await _emailService.SendEmail(
                    ticket.User.Email,
                    "Ticket Resolved",
                    $"Hello {ticket.User.Name}, your ticket '{ticket.Description}' has been resolved."
                );
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Status updated successfully" });
        }

        // ✅ CHECK EXPIRY (EXPIRED MAIL)
        [HttpPut("check-expiry")]
        public async Task<IActionResult> CheckExpiry()
        {
            var now = DateTime.UtcNow;

            var tickets = await _context.Tickets
                .Where(t => t.Status != TicketStatus.Resolved &&
                            t.ExpiryDate <= now &&
                            !t.IsExpired)
                .Include(t => t.User)
                .ToListAsync();

            foreach (var ticket in tickets)
            {
                ticket.Status = TicketStatus.Expired;
                ticket.IsExpired = true;

                await _emailService.SendEmail(
                    ticket.User.Email,
                    "Ticket Expired",
                    $"Hello {ticket.User.Name}, your ticket '{ticket.Description}' has expired without resolution."
                );
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Expiry check completed" });
        }
    }
}
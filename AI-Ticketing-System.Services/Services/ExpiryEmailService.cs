using AI_Ticketing_System.Core.Entities;
using AI_Ticketing_System.Infrastructure.Data;
using AI_Ticketing_System.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class ExpiryEmailService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ExpiryEmailService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AIAppDbContext>();
            var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();

            var now = DateTime.UtcNow;

            var tickets = await context.Tickets
                .Where(t => t.Status != TicketStatus.Resolved && t.ExpiryDate <= now && !t.IsExpired)
                .Include(t => t.User)
                .ToListAsync();

            foreach (var ticket in tickets)
            {
                ticket.Status = TicketStatus.Expired;
                ticket.IsExpired = true;

                await emailService.SendEmail(
                    ticket.User.Email,
                    "Ticket Expired",
                    $"Hello {ticket.User.Name}, your ticket '{ticket.Description}' has expired without resolution."
                );
            }

            await context.SaveChangesAsync();

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // check every 5 mins
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AI_Ticketing_System.Infrastructure.Data
{
    public class AIAppDbContextFactory : IDesignTimeDbContextFactory<AIAppDbContext>
    {
        public AIAppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AIAppDbContext>();

            // <-- Direct connection string avoids appsettings.json
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=AITicketingDB;Trusted_Connection=True;MultipleActiveResultSets=true");

            return new AIAppDbContext(optionsBuilder.Options);
        }
    }
}
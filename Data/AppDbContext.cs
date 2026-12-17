using Microsoft.EntityFrameworkCore;
using SmartSupportAPI.Models;

namespace SmartSupportAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<DailyAnalyticsSummary> DailyAnalyticsSummaries => Set<DailyAnalyticsSummary>();
    }
}
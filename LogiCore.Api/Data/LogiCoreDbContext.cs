using Microsoft.EntityFrameworkCore;
using LogiCore.Api.Models;

namespace LogiCore.Api.Data
{
    public class LogiCoreDbContext : DbContext
    {
        public LogiCoreDbContext(DbContextOptions<LogiCoreDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
    }
}

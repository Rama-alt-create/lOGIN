using lOGIN.Models;
using Microsoft.EntityFrameworkCore;

namespace lOGIN.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Login> Logins { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}
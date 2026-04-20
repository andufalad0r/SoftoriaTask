using Microsoft.EntityFrameworkCore;
using SoftoriaTask.Domain;

namespace SoftoriaTask.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Token> Tokens { get; set; }
    }
}

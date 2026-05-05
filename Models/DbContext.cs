using Microsoft.EntityFrameworkCore;
using SecurePass_AI.Models;

namespace SecurePass_AI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PasswordEntry> Passwords { get; set; }
    }
}
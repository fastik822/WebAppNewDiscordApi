using Microsoft.EntityFrameworkCore;
using WebAppNewDiscordApi.Entities;

namespace WebAppNewDiscordApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}

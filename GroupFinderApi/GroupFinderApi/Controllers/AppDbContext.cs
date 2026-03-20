using GroupFinderApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GroupFinderApi.Controllers
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; } // represents users table
        public DbSet<Group> Groups { get; set; } // represents groups table
        public DbSet<JoinGroup> GroupMembers { get; set; } // represents groupmembers table
    }
}

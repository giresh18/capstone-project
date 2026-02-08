using Microsoft.EntityFrameworkCore;
using PolicyManagementApp.Entities;

namespace PolicyManagementApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Policy> Policies { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<PolicyEnrollment> PolicyEnrollments { get; set; }
    }
}
using Microsoft.EntityFrameworkCore;
using RCBakeryFullStack.Models;

namespace RCBakeryFullStack.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<OrderRequest> Orders { get; set; }
    }
}
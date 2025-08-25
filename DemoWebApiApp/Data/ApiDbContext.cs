using DemoWebApiApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebApiApp.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
        {

        }
        
        public DbSet<Driver> Drives { get; set; }
    }
}
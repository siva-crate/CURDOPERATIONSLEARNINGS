using CURDOPERATIONSLEARNINGS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CURDOPERATIONSLEARNINGS.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}

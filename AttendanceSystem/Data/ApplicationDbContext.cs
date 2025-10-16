using AttendanceSystem.Model;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Data
{
    public class ApplicationDbContext: DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee>Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

    }
}

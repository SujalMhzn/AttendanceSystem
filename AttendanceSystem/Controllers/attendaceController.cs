using AttendanceSystem.Data;
using AttendanceSystem.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class attendaceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public attendaceController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Attendance>>> GetAttendance()
        {
            var attendance = await _context.Attendances.Include(a => a.Employee).ToListAsync();
            return Ok(attendance);

        }

        [HttpPost("checkin/{employeeId}")]

        public async Task<ActionResult> CheckIn(int employeeId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null)
            {
                return NotFound("Invalid EmployeeId");
            }
            var attendanceToday = new Attendance
            {
                EmployeeId = employee.Id,

                CheckIn = DateTime.Now
            };

            _context.Attendances.Add(attendanceToday);
            await _context.SaveChangesAsync();
            return Ok("checked IN  Successfully");
        }

        [HttpPut("checkout/{attendanceId}")]

        public async Task<ActionResult> CheckOut(int attendanceId)
        {
            var record = await _context.Attendances.FindAsync(attendanceId);
            if (record == null)
            {
                return NotFound();

            }
            record.CheckOut = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok("Checked Out Successfully");
        
        }

    }
}

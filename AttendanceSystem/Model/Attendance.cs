namespace AttendanceSystem.Model
{
    public class Attendance
    {
        public int id { get; set; }

        public int EmployeeId { get; set; }

        public DateTime CheckIn { get; set; } = DateTime.Now;

        public DateTime? CheckOut { get; set; }

        public Employee Employee { get; set; }


    }
}

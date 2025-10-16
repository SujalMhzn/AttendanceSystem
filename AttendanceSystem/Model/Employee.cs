namespace AttendanceSystem.Model
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Now;


    }
}

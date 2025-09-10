namespace Domain.Entities
{
    public class Attendance : BaseEntity<int>
    {
        public DateTime Date { get; set; }
        public TimeSpan? ClockIn { get; set; }
        public TimeSpan? ClockOut { get; set; }

        // Navigation Property to Employee One2Many
        public Employee Employee { get; set; }
        public int EmployeeId { get; set; }
    }
}

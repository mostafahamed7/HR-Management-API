namespace Shared.DTOs
{
    public record AttendanceDto
    {
        public int Id { get; set; }
        public DateTime Date { get; init; }
        public TimeSpan? ClockIn { get; init; }
        public TimeSpan? ClockOut { get; init; }

        public string EmployeeName { get; init; }
        }
}

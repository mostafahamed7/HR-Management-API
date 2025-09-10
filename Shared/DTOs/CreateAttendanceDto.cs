namespace Shared.DTOs
{
    public record CreateAttendanceDto
    {
        public int EmployeeId { get; init; }
        public DateTime Date { get; init; }
        public TimeSpan? ClockIn { get; init; }
        public TimeSpan? ClockOut { get; init; }
    }
}

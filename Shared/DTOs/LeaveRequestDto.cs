using Domain.Entities.Enums;

namespace Shared.DTOs
{
    public record LeaveRequestDto
    {
        public int Id { get; init; }
        public string EmployeeName { get; init; } = string.Empty;
        public DateTime FromDate { get; init; }
        public DateTime ToDate { get; init; }
        public LeaveType LeaveTypes { get; init; }
        public LeaveStatus Status { get; init; }
    }
}

using System.ComponentModel.DataAnnotations;
using Domain.Entities.Enums;

namespace Shared.DTOs
{
    public record CreateLeaveRequestDto
    {
        public int EmployeeId { get; init; }

        public DateTime FromDate { get; init; }

        public DateTime ToDate { get; init; }

        public LeaveType LeaveTypes { get; init; }
    }
}

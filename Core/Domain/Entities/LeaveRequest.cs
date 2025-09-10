using Domain.Entities.Enums;

namespace Domain.Entities
{
    public class LeaveRequest : BaseEntity<int>
    {

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public LeaveType LeaveTypes { get; set; } = LeaveType.Emergency;

        // Navigation Property to Employee One2Many
        public Employee Employee { get; set; }
        public int EmployeeId { get; set; }
    }
}

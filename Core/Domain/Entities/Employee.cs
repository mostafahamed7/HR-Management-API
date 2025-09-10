using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Employee : BaseEntity<int>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        [Required]
        public string Email { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string? JobTitle { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }

        // Navigation Properties
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
    }
}

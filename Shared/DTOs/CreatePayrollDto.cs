namespace Shared.DTOs
{
    public record CreatePayrollDto
    {
        public int EmployeeId { get; init; }
        public decimal Deductions { get; init; }
        public decimal Bonuses { get; init; }
        public DateTime PayDate { get; init; } = DateTime.UtcNow;
    }
}

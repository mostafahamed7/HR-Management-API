namespace Shared.DTOs
{
    public record PayrollDto
    {
        public int Id { get; init; }
        public decimal BaseSalary { get; init; }
        public decimal Deductions { get; init; }
        public decimal Bonuses { get; init; }
        public decimal NetSalary { get; init; }
        public DateTime PayDate { get; init; }

        public string EmployeeName { get; init; }
    }
}

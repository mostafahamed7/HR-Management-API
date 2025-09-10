namespace Domain.Entities
{
    public class Payroll : BaseEntity<int>
    {
        public decimal BaseSalary { get; set; }
        public decimal Deductions { get; set; }
        public decimal Bonuses { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime PayDate { get; set; }

        // Navigation Property to Employee One2Many
        public Employee Employee { get; set; }
        public int EmployeeId { get; set; }
    }
}

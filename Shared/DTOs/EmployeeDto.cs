namespace Shared.DTOs
{
    public record EmployeeDto
    {
        public int Id { get; init; }
        public string? FullName { get; init; }
        public string Email { get; init; } = string.Empty;
        public string? Department { get; init; }
        public string? JobTitle { get; init; }
        public decimal Salary { get; init; }
    }
}

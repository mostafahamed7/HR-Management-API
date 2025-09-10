using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs
{
    public record CreateEmployeeDto
    {
        [MaxLength(100)]
        public string? FirstName { get; init; }

        [MaxLength(100)]
        public string? LastName { get; init; }

        [EmailAddress]
        public string? Email { get; init; }

        public string? Department { get; init; }
        public string? JobTitle { get; init; }
        public decimal Salary { get; init; }
    }
}

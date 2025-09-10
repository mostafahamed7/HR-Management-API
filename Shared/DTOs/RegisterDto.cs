using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs
{
    public record RegisterDto
    {
        [Required(ErrorMessage = "EmployeeName is Required")]
        public string EmployeeName { get; init; }

        [Required(ErrorMessage = "UserName is Required")]
        public string UserName { get; init; }

        [Required(ErrorMessage = "Email is Required")]
        public string Email { get; init; }

        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; init; }
    }
}

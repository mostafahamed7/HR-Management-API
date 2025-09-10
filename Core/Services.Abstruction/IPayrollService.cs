using Shared;
using Shared.DTOs;

namespace Services.Abstruction
{
    public interface IPayrollService
    {
        public Task<IEnumerable<PayrollDto>> GetAllPayrollsAsync(SpceParams parameters);
        public Task<PayrollDto> GeneratePayrollAsync(CreatePayrollDto dto);
        public Task<IEnumerable<PayrollDto>> GetPayrollsByEmployeeIdAsync(int employeeId);
    }
}

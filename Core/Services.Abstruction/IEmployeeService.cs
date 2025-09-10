using Shared;
using Shared.DTOs;

namespace Services.Abstruction
{
    public interface IEmployeeService
    {
        public Task<PaginatedResult<EmployeeDto>> GetAllEmpsAsync(SpceParams parameters);
        public Task<EmployeeDto?> GetEmpByIdAsync(int id);
        public Task<EmployeeDto> CreateEmpAsync(CreateEmployeeDto dto);
        public Task<EmployeeDto?> UpdateEmpAsync(int id, CreateEmployeeDto dto);
        public Task<bool> DeleteEmpAsync(int id);
    }
}

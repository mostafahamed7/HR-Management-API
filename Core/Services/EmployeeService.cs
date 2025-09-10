using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Services.Abstruction;
using Services.Specifications;
using Shared;
using Shared.DTOs;

namespace Services
{
    public class EmployeeService(IUnitOfWork unitOfWork, IMapper mapper) : IEmployeeService
    {
        public async Task<PaginatedResult<EmployeeDto>> GetAllEmpsAsync(SpceParams parameters)
        {
            var repo = unitOfWork.GetRepository<Employee, int>();
            var spec = new EmployeeSpecification(parameters);
            var employees = await repo.GetAllAsync(spec);
            var Count =  employees.Count();
            var empResult = mapper.Map<IEnumerable<EmployeeDto>>(employees);

            var totalCount = await repo.CountAsync(new EmployeeSpecification(new SpceParams
            {
                Search = parameters.Search
            }));

            var Result = new PaginatedResult<EmployeeDto>(
                parameters.PageSize,
                totalCount,
                Count,
                empResult
            );

            return Result;
        }

        public async Task<EmployeeDto?> GetEmpByIdAsync(int id) => await unitOfWork.GetRepository<Employee, int>().GetByIdAsync(id) is Employee emp ? mapper.Map<EmployeeDto>(emp) : null;

        public async Task<EmployeeDto> CreateEmpAsync(CreateEmployeeDto dto)
        {
            var repo = unitOfWork.GetRepository<Employee, int>();
            var employee = mapper.Map<Employee>(dto);
            await repo.AddAsync(employee);
            await unitOfWork.SaveChangesAsync();
            return mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto?> UpdateEmpAsync(int id, CreateEmployeeDto dto)
        {
            var repo = unitOfWork.GetRepository<Employee, int>();

            var employee = await repo.GetByIdAsync(id);

            if (employee == null) return null;

            mapper.Map(dto, employee);

            repo.Update(employee);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<EmployeeDto>(employee);
        }

        public async Task<bool> DeleteEmpAsync(int id)
        {
            var repo = unitOfWork.GetRepository<Employee, int>();

            var employee = await repo.GetByIdAsync(id);

            if (employee == null) return false;

            repo.Delete(employee);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}

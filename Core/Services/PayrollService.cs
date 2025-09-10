using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Services.Abstruction;
using Services.Specifications;
using Shared;
using Shared.DTOs;

namespace Services
{
    public class PayrollService(IUnitOfWork unitOfWork, IMapper mapper) : IPayrollService
    {
        public async Task<IEnumerable<PayrollDto>> GetAllPayrollsAsync(SpceParams parameters)
        {
            var repo = unitOfWork.GetRepository<Payroll, int>();
            var spec = new PayrollWithEmployeeSpecification(parameters);
            var payrolls = await repo.GetAllAsync(spec);
            return mapper.Map<IEnumerable<PayrollDto>>(payrolls);
        }

        public async Task<IEnumerable<PayrollDto>> GetPayrollsByEmployeeIdAsync(int employeeId)
        {
            var repo = unitOfWork.GetRepository<Payroll, int>();
            var spec = new PayrollWithEmployeeSpecification(employeeId);
            var payrolls = (await repo.GetAllAsync(spec))
                            .Where(p => p.EmployeeId == employeeId)
                            .ToList();

            return mapper.Map<IEnumerable<PayrollDto>>(payrolls);
        }

        public async Task<PayrollDto> GeneratePayrollAsync(CreatePayrollDto dto)
        {
            var employeeRepo = unitOfWork.GetRepository<Employee, int>();
            var payrollRepo = unitOfWork.GetRepository<Payroll, int>();

            var employee = await employeeRepo.GetByIdAsync(dto.EmployeeId);
            if (employee == null) return null;

            var payroll = mapper.Map<Payroll>(dto);
            payroll.BaseSalary = employee.Salary;
            payroll.NetSalary = employee.Salary - dto.Deductions + dto.Bonuses;

            await payrollRepo.AddAsync(payroll);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<PayrollDto>(payroll);
        }

    }
}

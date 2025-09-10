using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Services.Abstruction;
using Shared;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IEmployeeService> _employeeService;
        private readonly Lazy<ILeaveService> _leaveService;
        private readonly Lazy<IAttendanceService> _attendanceService;
        private readonly Lazy<IPayrollService> _payrollService;
        private readonly Lazy<IAuthenticationServices> _authenticationServices;

        public ServiceManager(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IOptions<JwtOptions> options,
            UserManager<Domain.Entities.Identity.User> userManager
            )
        {
            _employeeService = new Lazy<IEmployeeService>(() => new EmployeeService(unitOfWork, mapper));
            _leaveService = new Lazy<ILeaveService>(() => new LeaveService(unitOfWork, mapper));
            _attendanceService = new Lazy<IAttendanceService>(() => new AttendanceService(unitOfWork, mapper));
            _payrollService = new Lazy<IPayrollService>(() => new PayrollService(unitOfWork, mapper));
            _authenticationServices = new Lazy<IAuthenticationServices>(() => new AuthenticationServices(userManager, options));
        }


        public IEmployeeService EmployeeService => _employeeService.Value;

        public ILeaveService LeaveService => _leaveService.Value;

        public IAttendanceService AttendanceService => _attendanceService.Value;

        public IPayrollService PayrollService => _payrollService.Value;

        public IAuthenticationServices AuthenticationServices => _authenticationServices.Value;
    }
}

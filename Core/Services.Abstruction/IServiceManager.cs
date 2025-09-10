namespace Services.Abstruction
{
    public interface IServiceManager
    {
        public IEmployeeService EmployeeService { get; }

        public ILeaveService LeaveService { get; }

        public IAttendanceService AttendanceService { get; }

        public IPayrollService PayrollService { get; }

        public IAuthenticationServices AuthenticationServices { get; }
    }
}

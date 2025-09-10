using Shared.DTOs;

namespace Services.Abstruction
{
    public interface IAttendanceService
    {
        public Task<IEnumerable<AttendanceDto>> GetAttendanceByEmployeeIdAsync(int employeeId);
        public Task<AttendanceDto> ClockInAsync(int employeeId);
        public Task<AttendanceDto> ClockOutAsync(int employeeId);
    }
}

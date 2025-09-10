using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Services.Abstruction;
using Services.Specifications;
using Shared.DTOs;

namespace Services
{
    public class AttendanceService(IUnitOfWork unitOfWork, IMapper mapper) : IAttendanceService
    {
        public async Task<IEnumerable<AttendanceDto>> GetAttendanceByEmployeeIdAsync(int employeeId)
        {
            var repo = unitOfWork.GetRepository<Attendance, int>();
            var spec = new AttendanceWithEmployeeNameSpecification(employeeId);
            var attendances = (await repo.GetAllAsync(spec))
                           .Where(a => a.EmployeeId == employeeId)
                           .ToList();

            return mapper.Map<IEnumerable<AttendanceDto>>(attendances);
        }

        public async Task<AttendanceDto> ClockInAsync(int employeeId)
        {
            var today = DateTime.Today;

            var repo = unitOfWork.GetRepository<Attendance, int>();
            var existing = await repo.FirstOrDefaultAsync(
                    a => a.EmployeeId == employeeId && a.Date == today
            );

            if (existing != null && existing.ClockIn != null)
                return mapper.Map<AttendanceDto>(existing);

            var attendance = existing ?? new Attendance
            {
                EmployeeId = employeeId,
                Date = today
            };

            attendance.ClockIn = DateTime.Now.TimeOfDay;

            if (existing == null)
                await repo.AddAsync(attendance);

            await unitOfWork.SaveChangesAsync();

            return mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<AttendanceDto> ClockOutAsync(int employeeId)
        {
            var today = DateTime.Today;
            var repo = unitOfWork.GetRepository<Attendance, int>();

            var existing = await repo.FirstOrDefaultAsync(
                 a => a.EmployeeId == employeeId && a.Date == today
            );

            if (existing == null || existing.ClockIn == null)
                return null;

            existing.ClockOut = DateTime.Now.TimeOfDay;
            repo.Update(existing);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<AttendanceDto>(existing);
        }
    }
}

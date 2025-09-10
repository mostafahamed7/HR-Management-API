using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation;
using Services.Abstruction;

namespace Presintation.Controllers
{
    [Authorize(Roles = Roles.Employee)]
    public class AttendanceController(IServiceManager serviceManager) : ApiController
    {
        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetAttendanceByEmployee(int employeeId)
        {
            var result = await serviceManager.AttendanceService.GetAttendanceByEmployeeIdAsync(employeeId);
            return Ok(result);
        }

        [HttpPost("{employeeId}/clockin")]
        public async Task<IActionResult> ClockIn(int employeeId)
        {
            var result = await serviceManager.AttendanceService.ClockInAsync(employeeId);
            if (result == null) return BadRequest("Unable to clock in.");
            return Ok(result);
        }

        [HttpPost("{employeeId}/clockout")]
        public async Task<IActionResult> ClockOut(int employeeId)
        {
            var result = await serviceManager.AttendanceService.ClockOutAsync(employeeId);
            if (result == null) return BadRequest("Unable to clock out.");
            return Ok(result);
        }
    }
}

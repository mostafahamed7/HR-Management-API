using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation;
using Services.Abstruction;
using Shared;
using Shared.DTOs;
using System.Data;

namespace Presintation.Controllers
{
    [Authorize(Roles = $"{Roles.HR},{Roles.Admin}")]
    public class PayrollController(IServiceManager serviceManager) : ApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] SpceParams parameters)
        {
            var result = await serviceManager.PayrollService.GetAllPayrollsAsync(parameters);
            return Ok(result);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var result = await serviceManager.PayrollService.GetPayrollsByEmployeeIdAsync(employeeId);
            if (!result.Any()) return NotFound("No payroll records found for this employee.");
            return Ok(result);
        }

        [HttpPost("Generate")]
        public async Task<IActionResult> Generate([FromBody] CreatePayrollDto dto)
        {
            var result = await serviceManager.PayrollService.GeneratePayrollAsync(dto);
            if (result == null) return NotFound($"Employee with Id {dto.EmployeeId} not found.");
            return Ok(result);
        }
    }
}

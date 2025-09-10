using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation;
using Services.Abstruction;
using Shared;
using Shared.DTOs;

namespace Presintation.Controllers
{
    [Authorize(Roles = $"{Roles.Admin},{Roles.HR}")]
    public class EmployeeController(IServiceManager serviceManager) : ApiController
    {
        // Get All Employees
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllEmployees([FromQuery] SpceParams parameters)
        {
            var employees = await serviceManager.EmployeeService.GetAllEmpsAsync(parameters);
            return Ok(employees);
        }

        // Get Employee By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await serviceManager.EmployeeService.GetEmpByIdAsync(id);
            return Ok(employee);
        }

        // Create New Employee
        [HttpPost("createEmployee")]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto employee)
        {
            var createdEmployee = await serviceManager.EmployeeService.CreateEmpAsync(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = createdEmployee.Id }, createdEmployee);
        }

        // Update Employee
        [HttpPut("updateEmployee/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] CreateEmployeeDto employee)
        {
            var updatedEmployee = await serviceManager.EmployeeService.UpdateEmpAsync(id, employee);
            return Ok(updatedEmployee);
        }

        // Delete Employee
        [HttpDelete("deleteEmployee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deletedEmpoyee = await serviceManager.EmployeeService.DeleteEmpAsync(id);
            if (!deletedEmpoyee) return NotFound();
            return NoContent();
        }

    }
}

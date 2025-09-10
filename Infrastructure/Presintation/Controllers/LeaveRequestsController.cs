using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation;
using Services.Abstruction;
using Shared;
using Shared.DTOs;

namespace Presintation.Controllers
{
    public class LeaveRequestsController(IServiceManager serviceManager) : ApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] SpceParams parameters)
        {
            var leaves = await serviceManager.LeaveService.GetAllAsync(parameters);
            return Ok(leaves);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var leave = await serviceManager.LeaveService.GetByIdAsync(id);
            if (leave == null) return NotFound();
            return Ok(leave);
        }

        [HttpPost("CreateLeaveRequest")]
        [Authorize(Roles = Roles.Employee)]
        public async Task<IActionResult> Create(CreateLeaveRequestDto dto)
        {
            var created = await serviceManager.LeaveService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = $"{Roles.HR},{Roles.Admin}")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await serviceManager.LeaveService.ApproveAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}/reject")]
        [Authorize(Roles = $"{Roles.HR},{Roles.Admin}")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await serviceManager.LeaveService.RejectAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}

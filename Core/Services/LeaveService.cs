using AutoMapper;
using Domain.Contracts;
using Domain.Entities;
using Domain.Entities.Enums;
using Services.Abstruction;
using Services.Specifications;
using Shared;
using Shared.DTOs;
using System.Reflection.Metadata;
using System.Security.Cryptography;

namespace Services
{
    public class LeaveService(IUnitOfWork unitOfWork, IMapper mapper) : ILeaveService
    {
        public async Task<IEnumerable<LeaveRequestDto>> GetAllAsync(SpceParams parameter)
        {
            var repo = unitOfWork.GetRepository<LeaveRequest, int>();
            var spec = new LeaveRequestWithEmployeeSpecification(parameter);
            var leaves = await repo.GetAllAsync(spec);
            return mapper.Map<IEnumerable<LeaveRequestDto>>(leaves);
        }

        public async Task<LeaveRequestDto?> GetByIdAsync(int id)
        {
            var repo = unitOfWork.GetRepository<LeaveRequest, int>();
            var spec = new LeaveRequestWithEmployeeSpecification(id);
            var leave = await repo.GetByIdAsync(spec);
            return mapper.Map<LeaveRequestDto?>(leave);
        }

        public async Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto)
        {
            var repo = unitOfWork.GetRepository<LeaveRequest, int>();
            var leave = mapper.Map<LeaveRequest>(dto);

            await repo.AddAsync(leave);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<LeaveRequestDto>(leave);
        }

        public async Task<LeaveRequestDto?> ApproveAsync(int id)
        {
            var repo = unitOfWork.GetRepository<LeaveRequest, int>();
            var leave = await repo.GetByIdAsync(id);
            if (leave == null) return null;

            leave.Status = LeaveStatus.Approved;
            repo.Update(leave);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<LeaveRequestDto>(leave);
        }

        public async Task<LeaveRequestDto?> RejectAsync(int id)
        {
            var repo = unitOfWork.GetRepository<LeaveRequest, int>();
            var leave = await repo.GetByIdAsync(id);
            if (leave == null) return null;

            leave.Status = LeaveStatus.Rejected;
            repo.Update(leave);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<LeaveRequestDto>(leave);
        }
    }
}

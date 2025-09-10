using Shared;
using Shared.DTOs;

namespace Services.Abstruction
{
    public interface ILeaveService
    {
        Task<IEnumerable<LeaveRequestDto>> GetAllAsync(SpceParams parameter);
        Task<LeaveRequestDto?> GetByIdAsync(int id);
        Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto);
        Task<LeaveRequestDto?> ApproveAsync(int id);
        Task<LeaveRequestDto?> RejectAsync(int id);
    }
}

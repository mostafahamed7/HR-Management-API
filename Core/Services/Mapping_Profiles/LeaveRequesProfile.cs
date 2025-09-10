using AutoMapper;
using Domain.Entities;
using Shared.DTOs;

namespace Services.Mapping_Profiles
{
    public class LeaveRequesProfile : Profile
    {
        public LeaveRequesProfile()
        {
            CreateMap<LeaveRequest, LeaveRequestDto>()
                        .ForMember(dest => dest.EmployeeName,
                                            opt => opt.MapFrom(src => src.Employee.FirstName + " " + src.Employee.LastName));

            CreateMap<CreateLeaveRequestDto, LeaveRequest>();
        }
    }
}

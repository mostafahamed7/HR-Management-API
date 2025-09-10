using AutoMapper;
using Domain.Entities;
using Shared.DTOs;

namespace Services.Mapping_Profiles
{
    public class AttendanceProfile : Profile
    {
        public AttendanceProfile()
        {
            CreateMap<Attendance, AttendanceDto>()
           .ForMember(dest => dest.EmployeeName,
                      opt => opt.MapFrom(src => src.Employee.FirstName + " " + src.Employee.LastName));

            CreateMap<CreateAttendanceDto, Attendance>();
        }
    }
}

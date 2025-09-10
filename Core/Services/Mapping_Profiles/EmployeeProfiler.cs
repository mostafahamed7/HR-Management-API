using AutoMapper;
using Domain.Entities;
using Shared.DTOs;

namespace Services.Mapping_Profiles
{
    public class EmployeeProfiler : Profile
    {
        public EmployeeProfiler()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.FullName,
                           opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));

            CreateMap<CreateEmployeeDto, Employee>();
        }
    }
}

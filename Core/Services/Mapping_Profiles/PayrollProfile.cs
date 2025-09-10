using AutoMapper;
using Domain.Entities;
using Shared.DTOs;

namespace Services.Mapping_Profiles
{
    public class PayrollProfile : Profile
    {
        public PayrollProfile()
        {
            CreateMap<Payroll, PayrollDto>()
            .ForMember(dest => dest.EmployeeName,
                       opt => opt.MapFrom(src => src.Employee.FirstName + " " + src.Employee.LastName));

            CreateMap<CreatePayrollDto, Payroll>()
                .ForMember(dest => dest.BaseSalary, opt => opt.Ignore())
                .ForMember(dest => dest.NetSalary, opt => opt.Ignore());
        }
    }
}

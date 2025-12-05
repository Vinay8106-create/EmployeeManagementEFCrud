using AutoMapper;
using EmployeeManagement.Domain.Model;
using EmployeeManagement.Dto;


namespace EmployeeManagement.Application.Interface.Mapper
{
    public class MappingProfile : Profile
    {
        // craete a constructor and map DTO's to Model Entities
        public MappingProfile()
        {
            CreateMap<EmployeeDto, Employee>();
            CreateMap<Employee, EmployeeDto>();
        }
    }
}

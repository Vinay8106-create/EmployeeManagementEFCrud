using EmployeeManagement.Dto;



namespace EmployeeManagement.Application.Interface.IService
{
    public interface IEmployeeService
    {
        // Service layer is used for validations and business logics
        Task<EmployeeDto> CreateEmployee(EmployeeDto request);
    }
}

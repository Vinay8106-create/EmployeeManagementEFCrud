using AutoMapper;
using EmployeeManagement.Application.Interface.IService;
using EmployeeManagement.Application.Interface.Uow;
using EmployeeManagement.Domain.Model;
using EmployeeManagement.Dto;


namespace EmployeeManagement.Application.Service
{
    public class ApplicationService : IEmployeeService
    {
        // here, in this class i have to give validations, business logics by converting the entities with AutoMapper
        private readonly IMapper _mapper;
        private readonly IApplicationUow _applicationUow;

        public ApplicationService(IMapper mapper, IApplicationUow applicationUow)
        {
            _mapper = mapper;
            _applicationUow = applicationUow;
        }

        // create method
        public async Task<EmployeeDto> CreateEmployee (EmployeeDto request)
        {
                // since we got Dto request, to store in table convert it to Entity(Employee)
                var employee = _mapper.Map<Employee>(request);
                // after converting to employee, now add (add() method is in IEmployeeRepo : IRepository<> as AddAsync()
                await _applicationUow.EmployeeRepo.AddAsync(employee);  // this line will add's new employee in memory in saves in database
                await _applicationUow.SaveChangesAsync();
                var employeeDto = _mapper.Map<EmployeeDto>(employee);
                return employeeDto;
        }
    }
}

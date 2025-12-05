using EmployeeManagement.Application.Interface.IService;
using EmployeeManagement.Dto;
using Microsoft.AspNetCore.Mvc;



namespace EmployeeManagementEFCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        // pass this employeeService inside constructor
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee (EmployeeDto request)
        {
            var result = await _employeeService.CreateEmployee(request);
            return new OkObjectResult(result);  // returns value in JSON format with status code 200
        }

    }
}

using EmployeeManagement.Domain.Model;
using Galaxy.Application;


namespace EmployeeManagement.Application.Interface.IRepository
{
    public interface IEmployeeRepo : IRepository<Employee>
    {
        // usually we can declare all the CRUD related methods here, but since this repo is inheriting from IRepository<T>, which already has declared methods
        // so, we should not re-declare same methods here, it becomes duplicate and breaks clean architecture
        // here, declare only EmployeeSpecific methods not General CRUD methods

       

    }
}

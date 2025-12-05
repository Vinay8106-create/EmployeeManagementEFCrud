using EmployeeManagement.Application.Interface.IRepository;
using EmployeeManagement.Domain.Model;
using EmployeeManagement.Infra.DbContext;
using Galaxy.Infra;


namespace EmployeeManagement.Infra.Repository.EmployeeImplementation
{
    public class EmployeeRepo : Repository<Employee>, IEmployeeRepo
    {
        private EmployeeDbContext _dbContext;
        public EmployeeRepo(EmployeeDbContext context) : base (context)
        {
            _dbContext = context;
        }
    }
}

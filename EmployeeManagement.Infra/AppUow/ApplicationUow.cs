using EmployeeManagement.Application.Interface.IRepository;
using EmployeeManagement.Application.Interface.Uow;
using EmployeeManagement.Infra.DbContext;
using EmployeeManagement.Infra.Repository.EmployeeImplementation;
using Galaxy.Domain.Models;
using Galaxy.Infra;


namespace EmployeeManagement.Infra.AppUow
{
    public class ApplicationUow : ITGUow, IApplicationUow
    {
        private EmployeeDbContext _dbContext;

        public ApplicationUow(EmployeeDbContext dbContext, BaseRequestProfile baseRequestProfile, IServiceProvider provider) : base (dbContext, baseRequestProfile)
        {
            _dbContext = dbContext;
        }

        // Private field for lazy loading repository
        private IEmployeeRepo _employeeRepo;

        public IEmployeeRepo EmployeeRepo
        {
            get
            {
                return _employeeRepo ?? new EmployeeRepo(_dbContext);
            }
        }

    }
}

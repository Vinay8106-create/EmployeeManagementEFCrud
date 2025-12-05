using EmployeeManagement.Application.Interface.IRepository;
using Galaxy.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Application.Interface.Uow
{
    // access to repositories for Service(implementation) is given with this Unity of work
    // we need to register all the Repository interfaces here
    public interface IApplicationUow : IUow
    {
        IEmployeeRepo EmployeeRepo { get; }
    }
}

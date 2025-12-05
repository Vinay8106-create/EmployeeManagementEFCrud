using EmployeeManagement.Application.Interface.Uow;
using EmployeeManagement.Infra.AppUow;
using Galaxy.Application;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infra
{
    public static class IOC
    {
        public static void RegisterInfrastructure(this IServiceCollection service)
        {
            service.AddScoped<ApplicationUow>();  // scoped : only one instance per http request, infra layers .class
            service.AddScoped<IApplicationUow>(x => x.GetRequiredService<ApplicationUow>()); // Application layer's class
            service.AddScoped<IUow>(x => x.GetRequiredService<ApplicationUow>());   // Galaxy.Application layer's class


        }
    }
}

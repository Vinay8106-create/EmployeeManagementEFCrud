using Galaxy.Infra;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Domain.Model;
using EmployeeManagement.Infra.Builder;

namespace EmployeeManagement.Infra.DbContext
{
    public class EmployeeDbContext : ITGDbContext
    {
        public EmployeeDbContext(DbContextOptions options, IServiceProvider provider) : base(options, provider)
        {
            // this class does'nt handle anything itself, it just passes the connection params to base()

        }

        // now, inorder to communicate EFCore with your entity inside the DB, i have to declare a DbSet property with entity name
        public DbSet<Employee> Employees { get; set; }  // this line tells EF that, there is an entity called Employee in DB, get access to it and perform operations on it


        // create configure methods
        // below method : “Apply the configuration for Employee when building the EF model.”
        // Applies Fluent API configuration for each entity
        public static void RegisterConfigurationEntityForModelCreation(ModelBuilder modelBuilder)
        {
            // Call Builder configuration class here
            new EmployeeConfiguration().Configure(modelBuilder.Entity<Employee>());
        }

        // create a method for register entity for model creation
        public override void RegisterEntityForModelCreation(ModelBuilder modelBuilder)
        {
            RegisterConfigurationEntityForModelCreation(modelBuilder);
            base.RegisterEntityForModelCreation(modelBuilder);
        }
    }
}

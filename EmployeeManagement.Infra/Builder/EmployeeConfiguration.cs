using EmployeeManagement.Domain.Model;
using Galaxy.Infra.EntityConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infra.Builder
{
    public class EmployeeConfiguration : BaseEntityConfiguration<Employee>
    {
        // create a method to configure entity properties
        public void ConfigureEntityProperties(EntityTypeBuilder<Employee> builder)
        {
            // builder has some inbuilt methods, use them
            builder.ToTable("Employee");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.FirstName).HasMaxLength(50);
            builder.Property(a => a.MiddleName).HasMaxLength(50);
            builder.Property(a => a.LastName).HasMaxLength(50);
            builder.Property(a => a.ContactNo).HasMaxLength(50);
            builder.Property(a => a.Email).HasMaxLength(50);
            builder.Property(a => a.StatusId);
            builder.Property(a => a.StatusValue).HasMaxLength(50);
        }

        // use Configure() from BaseEntityConfiguration<>
        public override void Configure(EntityTypeBuilder<Employee> builder)
        {
            ConfigureEntityProperties(builder);
            base.Configure(builder);
        }
    }
}

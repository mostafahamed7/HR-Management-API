using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Presistance.Data.Configrations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasMany(e => e.LeaveRequests)
                   .WithOne(l => l.Employee)
                   .HasForeignKey(l => l.EmployeeId);

            builder.HasMany(e => e.Attendances)
                   .WithOne(a => a.Employee)
                   .HasForeignKey(a => a.EmployeeId);

            builder.HasMany(e => e.Payrolls)
                   .WithOne(p => p.Employee)
                   .HasForeignKey(p => p.EmployeeId);

            builder.Property(e => e.Salary).HasColumnType("decimal(18,3)");

            builder.Property(e => e.FirstName)
                   .HasMaxLength(100);

            builder.Property(e => e.LastName)
                   .HasMaxLength(100);

            builder.Property(e => e.Email)
                   .HasMaxLength(200);

            builder.Property(e => e.Department)
                   .HasMaxLength(100);

            builder.Property(e => e.JobTitle)
                   .HasMaxLength(100);
        }
    }
}

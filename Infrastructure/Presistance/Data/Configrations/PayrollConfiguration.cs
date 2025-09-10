using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Presistance.Data.Configrations
{
    public class PayrollConfiguration : IEntityTypeConfiguration<Payroll>
    {
        public void Configure(EntityTypeBuilder<Payroll> builder)
        {
            builder.Property(p => p.BaseSalary)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Deductions)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Bonuses)
                   .HasColumnType("decimal(18,2)");

        }
    }
}

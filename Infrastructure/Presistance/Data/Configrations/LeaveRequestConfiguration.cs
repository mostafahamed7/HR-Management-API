using Domain.Entities;
using Domain.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Presistance.Data.Configrations
{
    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.Property(l => l.Status)
                   .HasConversion(
                    ls => ls.ToString(),
                    ls => Enum.Parse<LeaveStatus>(ls)
                    )
                   .IsRequired();

            builder.Property(l => l.LeaveTypes)
                   .HasConversion(
                    lt => lt.ToString(),
                    lt => Enum.Parse<LeaveType>(lt)
                    )
                   .IsRequired();
        }
    }
}

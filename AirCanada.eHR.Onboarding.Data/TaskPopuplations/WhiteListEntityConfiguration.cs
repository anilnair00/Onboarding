using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.TaskPopuplations
{
    public class WhiteListEntityConfiguration : IEntityTypeConfiguration<WhitelistDbEntity>
    {
        public void Configure(EntityTypeBuilder<WhitelistDbEntity> builder)
        {
            builder.ToTable(schema: "Checklist", name: "TaskPopulationWhitelist");
            builder.HasKey(wl => wl.Id);

            builder.Property(wl => wl.Id).UseIdentityColumn().IsRequired();
            builder.Property(wl => wl.TaskId).IsRequired();

            builder.Property(wl => wl.Country).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.StateProvince).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.Union).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.Branch).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.Band).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.Company).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.PensionPlan).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.EmploymentStatus).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.Status).HasMaxLength(5).IsRequired(false);
            builder.Property(wl => wl.BenefitStatus).HasMaxLength(5).IsRequired(false);

            builder.HasOne(wl => wl.Task).WithMany(t => t.Whitelist)
                .HasForeignKey(wl => wl.TaskId);
        }
    }
}

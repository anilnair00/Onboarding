using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.TaskPopuplations
{
    public class BlackListEntityConfiguration : IEntityTypeConfiguration<BlacklistDbEntity>
    {
        public void Configure(EntityTypeBuilder<BlacklistDbEntity> builder)
        {
            builder.ToTable(schema: "Checklist", name: "TaskPopulationBlacklist");
            builder.HasKey(bl => bl.Id);

            builder.Property(bl => bl.Id).UseIdentityColumn().IsRequired();
            builder.Property(bl => bl.TaskId).IsRequired();

            builder.Property(bl => bl.Country).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.StateProvince).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.Union).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.Branch).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.Band).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.Company).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.PensionPlan).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.EmploymentStatus).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.Status).HasMaxLength(5).IsRequired(false);
            builder.Property(bl => bl.BenefitStatus).HasMaxLength(5).IsRequired(false);

            builder.HasOne(bl => bl.Task).WithMany(t => t.Blacklist)
                .HasForeignKey(bl => bl.TaskId);
        }
    }
}

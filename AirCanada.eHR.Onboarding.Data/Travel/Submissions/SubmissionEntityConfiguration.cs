using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Travel.Submissions
{
    public class SubmissionEntityConfiguration : IEntityTypeConfiguration<SubmissionDbEntity>
    {
        public void Configure(EntityTypeBuilder<SubmissionDbEntity> builder)
        {
            builder.ToTable(schema: "Travel", name: "Submission");

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd().IsRequired();

            builder.Property(s => s.EmployeeId).HasMaxLength(10).IsRequired();
            builder.Property(s => s.SubmittedOn).IsRequired();
            builder.Property(s => s.ApprovedOn).IsRequired(false);
            builder.Property(s => s.ApprovedBy).HasMaxLength(10).IsRequired(false);
            builder.Property(s => s.Status).HasMaxLength(10).IsRequired();

            builder.HasOne(s => s.EmployeeProfile).WithMany()
                .HasForeignKey(s => s.EmployeeId)
                .IsRequired();

            builder.HasMany(s => s.Dependents).WithOne()
                .HasForeignKey(s => s.SubmissionId);
        }
    }
}

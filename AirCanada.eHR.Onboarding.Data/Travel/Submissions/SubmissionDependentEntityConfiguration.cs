using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Travel.Submissions
{
    public class SubmissionDependentEntityConfiguration : IEntityTypeConfiguration<SubmissionDependentDbEntity>
    {
        public void Configure(EntityTypeBuilder<SubmissionDependentDbEntity> builder)
        {
            builder.ToTable(schema: "Travel", name: "SubmissionDependent");
            builder.HasKey(sd => new { sd.SubmissionId, sd.DependentId });

            builder.Property(sd => sd.SubmissionId).IsRequired();
            builder.Property(sd => sd.DependentId).IsRequired();

            builder.HasOne(sd => sd.Dependent).WithMany()
                .HasForeignKey(sd => sd.DependentId)
                .IsRequired();
        }
    }
}

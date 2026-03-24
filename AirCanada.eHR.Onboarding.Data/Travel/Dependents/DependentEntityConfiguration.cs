using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Travel.Dependents
{
    public class DependentEntityConfiguration : IEntityTypeConfiguration<DependentDbEntity>
    {
        public void Configure(EntityTypeBuilder<DependentDbEntity> builder)
        {
            builder.ToTable(schema: "Travel", name: "Dependent");

            builder.HasKey(d => d.Id);
            builder.Property(d => d.Id).ValueGeneratedOnAdd().IsRequired();

            builder.Property(d => d.EmployeeId).HasMaxLength(10).IsRequired();
            builder.Property(d => d.FirstName).HasMaxLength(50).IsRequired();
            builder.Property(d => d.MiddleName).HasMaxLength(50).IsRequired(false);
            builder.Property(d => d.LastName).HasMaxLength(50).IsRequired();
            builder.Property(d => d.Relation).HasMaxLength(10).IsRequired();
            builder.Property(d => d.DateOfBirth).IsRequired();
            builder.Property(d => d.Gender).HasMaxLength(10);

            builder.HasOne(d => d.Attachment)
                .WithMany()
                .HasForeignKey(d => d.AttachmentId)
                .IsRequired(false);

            builder.HasOne(d => d.EmployeeProfile)
                .WithMany(ep => ep.Dependents)
                .HasForeignKey(d => d.EmployeeId)
                .IsRequired();
        }
    }
}

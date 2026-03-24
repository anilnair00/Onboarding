using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile
{
    public class EmployeeProfileEntityConfiguration : IEntityTypeConfiguration<EmployeeProfileDbEntity>
    {
        public void Configure(EntityTypeBuilder<EmployeeProfileDbEntity> builder)
        {
            builder.ToTable(schema: "Personal", name: "EmployeeProfile");

            builder.HasKey(e => e.EmployeeId);

            builder.Property(e => e.EmployeeId).HasMaxLength(10).IsRequired();
            builder.Property(e => e.MaritalStatus).HasMaxLength(10).IsRequired(false);
            builder.Property(e => e.MaritalStatusEffectiveDate).IsRequired(false);
            builder.Property(e => e.MaritalStatusDocumentId).IsRequired(false);

            builder.HasOne(e => e.MaritalStatusDocument).WithMany()
                .HasForeignKey(e => e.MaritalStatusDocumentId)
                .HasConstraintName("FK_EmployeeProfile_ToAttachment")
                .IsRequired(false);
        }
    }
}

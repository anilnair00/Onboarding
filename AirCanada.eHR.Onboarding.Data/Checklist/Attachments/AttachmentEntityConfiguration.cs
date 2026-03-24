using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Attachments
{
    public class AttachmentEntityConfiguration : IEntityTypeConfiguration<AttachmentDbEntity>
    {
        public void Configure(EntityTypeBuilder<AttachmentDbEntity> builder)
        {
            builder.ToTable(schema: "Checklist", name: "Attachment");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedOnAdd().IsRequired();

            builder.Property(a => a.EmployeeId).HasMaxLength(10).IsRequired();
            builder.Property(a => a.SubmittedOn).IsRequired();
            builder.Property(a => a.FileName).HasMaxLength(256).IsRequired();

            builder.HasOne(a => a.EmployeeProfile).WithMany(ep => ep.Attachments)
                .HasForeignKey(a => a.EmployeeId)
                .IsRequired();
        }
    }
}

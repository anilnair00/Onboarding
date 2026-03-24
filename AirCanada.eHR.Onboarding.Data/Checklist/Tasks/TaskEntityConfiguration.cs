using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Tasks
{
    public class TaskEntityConfiguration : IEntityTypeConfiguration<TaskDbEntity>
    {
        public void Configure(EntityTypeBuilder<TaskDbEntity> builder)
        {
            builder.ToTable(schema: "Checklist", name: "Task");

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).UseIdentityColumn();

            builder.Property(t => t.SectionId).IsRequired();
            builder.Property(t => t.Name).HasMaxLength(50).IsRequired();

            builder.HasOne(t => t.Section)
                .WithMany(s => s.Tasks)
                .HasForeignKey(t => t.SectionId);
        }
    }
}

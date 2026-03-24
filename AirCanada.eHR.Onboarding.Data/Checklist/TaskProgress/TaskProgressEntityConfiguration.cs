using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Checklist.TaskProgress
{
    public class TaskProgressEntityConfiguration : IEntityTypeConfiguration<TaskProgressDbEntity>
    {
        public void Configure(EntityTypeBuilder<TaskProgressDbEntity> builder)
        {
            builder.ToTable(schema: "Checklist", name: "TaskProgress");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id).ValueGeneratedOnAdd().IsRequired();
            builder.Property(t => t.EmployeeId).HasMaxLength(10).IsRequired();
            builder.Property(t => t.StartedOn).IsRequired();

            builder.HasOne(t => t.Task).WithMany(t => t.TaskProgresses).HasForeignKey(t => t.TaskId);
        }
    }
}

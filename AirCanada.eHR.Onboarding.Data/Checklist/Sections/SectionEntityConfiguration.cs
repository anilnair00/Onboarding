using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Sections
{
    public class SectionEntityConfiguration : IEntityTypeConfiguration<SectionDbEntity>
    {
        public void Configure(EntityTypeBuilder<SectionDbEntity> builder)
        {
            builder.ToTable(schema: "Checklist", name: "Section");

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).UseIdentityColumn();

            builder.Property(s => s.Name).HasMaxLength(50).IsRequired();
        }
    }
}

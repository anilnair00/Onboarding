using AirCanada.eHR.Onboarding.Data.Checklist.Attachments;
using AirCanada.eHR.Onboarding.Data.Checklist.Sections;
using AirCanada.eHR.Onboarding.Data.Checklist.TaskProgress;
using AirCanada.eHR.Onboarding.Data.Checklist.Tasks;
using AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile;
using AirCanada.eHR.Onboarding.Data.TaskPopuplations;
using AirCanada.eHR.Onboarding.Data.Travel.Dependents;
using AirCanada.eHR.Onboarding.Data.Travel.Submissions;
using Microsoft.EntityFrameworkCore;

namespace AirCanada.eHR.Onboarding.Data
{
    public class OnboardingContext : DbContext
    {
        public DbSet<SectionDbEntity> Sections { get; set; }
        public DbSet<TaskDbEntity> Tasks { get; set; }
        public DbSet<TaskProgressDbEntity> TaskProgresses { get; set; }
        public DbSet<EmployeeProfileDbEntity> EmployeeProfiles { get; set; }
        public DbSet<DependentDbEntity> Dependents { get; set; }
        public DbSet<AttachmentDbEntity> Attachments { get; set; }

        public OnboardingContext(DbContextOptions<OnboardingContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new SectionEntityConfiguration());
            modelBuilder.ApplyConfiguration(new TaskEntityConfiguration());
            modelBuilder.ApplyConfiguration(new TaskProgressEntityConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeProfileEntityConfiguration());
            modelBuilder.ApplyConfiguration(new DependentEntityConfiguration());
            modelBuilder.ApplyConfiguration(new SubmissionEntityConfiguration());
            modelBuilder.ApplyConfiguration(new SubmissionDependentEntityConfiguration());
            modelBuilder.ApplyConfiguration(new AttachmentEntityConfiguration());
            modelBuilder.ApplyConfiguration(new WhiteListEntityConfiguration());
            modelBuilder.ApplyConfiguration(new BlackListEntityConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}

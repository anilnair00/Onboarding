using System;
using System.Reflection;
using AirCanada.Core.Interfaces.DependencyInjection;
using AirCanada.eHR.Onboarding.Data.Checklist.Attachments;
using AirCanada.eHR.Onboarding.Data.Checklist.Sections;
using AirCanada.eHR.Onboarding.Data.Checklist.TaskProgress;
using AirCanada.eHR.Onboarding.Data.Checklist.Tasks;
using AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile;
using AirCanada.eHR.Onboarding.Data.Travel.Dependents;
using AirCanada.eHR.Onboarding.Data.Travel.Submissions;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AirCanada.eHR.Onboarding.Data
{
    public class Module : IModule
    {
        public void OnApplicationComposed(IServiceCollection serviceCollection, IConfiguration configuration)
        {
        }

        public void Register(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddTransient<ISectionRepository, SectionRepository>();
            serviceCollection.AddTransient<ITaskRepository, TaskRepository>();
            serviceCollection.AddTransient<ITaskProgressRepository, TaskProgressRepository>();
            serviceCollection.AddTransient<IAttachmentRepository, AttachmentRepository>();
            serviceCollection.AddTransient<IEmployeeProfileRepository, EmployeeProfileRepository>();
            serviceCollection.AddTransient<IDependentRepository, DependentRepository>();
            serviceCollection.AddTransient<ISubmissionRepository, SubmissionRepository>();

            serviceCollection.AddTransient(typeof(IDataRepository<>), typeof(DataRepository<>));


            serviceCollection.AddAutoMapper(Assembly.GetExecutingAssembly());

            serviceCollection.AddDbContextPool<OnboardingContext>(options =>
            {
                string? connectionString = configuration.GetConnectionString("OnboardingConnectionString");
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new ArgumentException("Database configuration missing (OnboardingConnectionString)");
                }

                int? commandTimeout = null;
                var timeoutString = configuration["Database:CommandTimeout"];
                if (int.TryParse(timeoutString, out int timeout))
                {
                    commandTimeout = timeout;
                }

                options.UseSqlServer(connectionString, x =>
                {
                    x.CommandTimeout(commandTimeout);
                    x.UseCompatibilityLevel(120);
                });

                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
        }
    }
}

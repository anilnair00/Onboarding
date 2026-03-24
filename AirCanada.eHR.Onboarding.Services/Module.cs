using AirCanada.Core.Interfaces.DependencyInjection;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Services.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Services.Travel;
using AirCanada.eHR.Onboarding.Services.Checklist;
using AirCanada.eHR.Onboarding.Services.Personal;
using AirCanada.eHR.Onboarding.Services.Templates;
using AirCanada.eHR.Onboarding.Services.Travel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AirCanada.eHR.Onboarding.Services
{
    public class Module : IModule
    {
        public void OnApplicationComposed(IServiceCollection serviceCollection, IConfiguration configuration)
        {
        }

        public void Register(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddTransient<ISectionService, SectionService>();
            serviceCollection.AddTransient<ITaskService, TaskService>();
            serviceCollection.AddTransient<ITaskProgressService, TaskProgressService>();
            serviceCollection.AddTransient<IDependentService, DependentService>();
            serviceCollection.AddTransient<IAttachmentService, AttachmentService>();
            serviceCollection.AddTransient<IEmployeeProfileService, EmployeeProfileService>();
            serviceCollection.AddTransient<ISubmissionService, SubmissionService>();

            serviceCollection.Configure<EmployeeTravelProfileEmail>((options) =>
            {
                configuration.GetSection(typeof(EmployeeTravelProfileEmail).Name).Bind(options);
            });

            new Core.Messaging.Module().Register(serviceCollection, configuration);
        }
    }
}

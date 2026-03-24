using AirCanada.Core.Interfaces.DependencyInjection;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Admin;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Files;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Profile;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel;
using AirCanada.eHR.Onboarding.Proxy.Admin;
using AirCanada.eHR.Onboarding.Proxy.Checklist;
using AirCanada.eHR.Onboarding.Proxy.Files;
using AirCanada.eHR.Onboarding.Proxy.Personal;
using AirCanada.eHR.Onboarding.Proxy.Profile;
using AirCanada.eHR.Onboarding.Proxy.Travel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection.Metadata;

namespace AirCanada.eHR.Onboarding.Proxy
{
    public class Module : IModule
    {
        public void OnApplicationComposed(IServiceCollection serviceCollection, IConfiguration configuration)
        {            
        }
                
        public void Register(IServiceCollection serviceCollection, IConfiguration configuration)
        {            
            serviceCollection.AddTransient<IProfileService, ProfileService>();
            serviceCollection.AddTransient<ITaskService, TaskService>();
            serviceCollection.AddTransient<ISectionService, SectionService>();
            serviceCollection.AddTransient<ITaskProgressService, TaskProgressService>();
            serviceCollection.AddTransient<IDependentService, DependentService>();
            serviceCollection.AddTransient<ISubmissionService, SubmissionService>();
            serviceCollection.AddTransient<IEmployeeProfileService, EmployeeProfileService>();
            serviceCollection.AddTransient<IAttachmentService, AttachmentService>();
            serviceCollection.AddTransient<IDocumentService, DocumentService>();
            serviceCollection.AddTransient<IAdminService, AdminService>();
        }
    }
}

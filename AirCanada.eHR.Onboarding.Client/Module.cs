using AirCanada.Core.Interfaces.DependencyInjection;
using AirCanada.eHR.Onboarding.Client.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Radzen;

namespace AirCanada.eHR.Onboarding.Client
{
    public class Module : IModule
    {       
        public void OnApplicationComposed(IServiceCollection serviceCollection, IConfiguration configuration)
        {
        }

        public void Register(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddScoped<AppState>();
        }
    }
}

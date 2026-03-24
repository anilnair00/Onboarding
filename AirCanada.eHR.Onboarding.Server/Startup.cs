using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AirCanada.Core.Proxy;
using AirCanada.eHR.Core.Server;
using AirCanada.eHR.Onboarding.Server.Configs;
using AirCanada.eHR.Onboarding.Server.Mapping;

namespace AirCanada.eHR.Onboarding.Server
{
    public class Startup : BaseStartup
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {
            //Configuration = configuration;
            Modules.Add(new Platform.Security.Proxy.Module());
            Modules.Add(new Platform.EmployeeProfile.Base.Proxy.Module());
            Modules.Add(new Data.Module());
            Modules.Add(new Services.Module());
            Modules.Add(new FileStorage.Module());
            Modules.Add(new AirCanada.Core.Logging.Module());

        }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public override void Register(IServiceCollection services)
        {            
            base.Register(services);
            services.AddProxyConfiguration(Configuration, "Proxies");
            services.AddAutoMapper(typeof(CommonMappingProfile));
        }        
    }
}

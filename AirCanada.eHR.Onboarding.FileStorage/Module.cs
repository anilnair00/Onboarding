using AirCanada.Core.Interfaces.DependencyInjection;
using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AirCanada.eHR.Onboarding.FileStorage
{
    public class Module : IModule
    {
        public void OnApplicationComposed(IServiceCollection serviceCollection, IConfiguration configuration)
        {
        }

        public void Register(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.Configure<FileSettings>(configuration.GetSection("FileStorage"));
            serviceCollection.AddTransient<IFileRepository, FileRepository>();
            serviceCollection.AddTransient<IEncryptedFileRepository, EncryptedFileRepository>();
            serviceCollection.AddTransient<ICryptoService, CryptoService>();
        }
    }
}

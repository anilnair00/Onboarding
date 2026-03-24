using System.Threading.Tasks;
using CoreUI = AirCanada.eHR.Core.UI.Module;

namespace AirCanada.eHR.Onboarding.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            CoreUI.Modules.Add(new Module());
            CoreUI.Modules.Add(new Proxy.Module());
            await CoreUI.InitializeAppAsync<App>(args, typeof(App).Namespace);
        }
    }
}

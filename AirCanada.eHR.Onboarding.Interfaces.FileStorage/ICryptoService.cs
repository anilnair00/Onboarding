using System.IO;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.FileStorage
{
    public interface ICryptoService
    {
        Task EncryptStreamAsync(Stream input, Stream output);

        Task DecryptStreamAsync(Stream input, Stream output);
    }
}

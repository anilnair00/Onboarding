using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using Microsoft.Extensions.Options;
using PgpCore;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.FileStorage
{
    public class CryptoService : ICryptoService
    {
        private readonly FileSettings _settings;

        public CryptoService(IOptions<FileSettings> settings)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public async Task EncryptStreamAsync(Stream input,  Stream output)
        {
            var publicKey = new EncryptionKeys(new FileInfo(_settings.PublicKey));
            var pgp = new PGP(publicKey);
            await pgp.EncryptStreamAsync(input, output);
        }

        public async Task DecryptStreamAsync(Stream input, Stream output)
        {
            var secretKey = new EncryptionKeys(new FileInfo(_settings.PrivateKey), _settings.Passphrase);
            var pgp = new PGP(secretKey);

            await pgp.DecryptStreamAsync(input,output);
        }
    }
}

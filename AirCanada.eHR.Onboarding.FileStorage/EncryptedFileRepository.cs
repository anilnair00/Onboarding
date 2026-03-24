using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.FileStorage
{
    public class EncryptedFileRepository : IEncryptedFileRepository
    {
        private readonly FileSettings _settings;
        private readonly ICryptoService _cryptoService;

        public EncryptedFileRepository(IOptions<FileSettings> options, ICryptoService cryptoService)
        {
            _settings = options?.Value  ?? throw new ArgumentNullException(nameof(options));
            _cryptoService = cryptoService ?? throw new ArgumentNullException(nameof(cryptoService));

            if (!Directory.Exists(_settings.BaseFolder))
            {
                Directory.CreateDirectory(_settings.BaseFolder);
            }
        }

        public async Task<bool> SaveFileAsync(Attachment attachment)
        {
            var path = Path.Combine(_settings.BaseFolder, attachment.Id.ToString());

            if (File.Exists(path)) return false;

            using (var inputStream = new MemoryStream(attachment.Content))
            {
                using (var fileStream = File.Create(path))
                {
                    await _cryptoService.EncryptStreamAsync(inputStream, fileStream);
                    return true;
                }
            }
        }

        public void DeleteFile(Attachment attachment)
        {
            var path = Path.Combine(_settings.BaseFolder, attachment.Id.ToString());

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        public async Task<Attachment> GetFileBytesAsync(Attachment attachment)
        {
            var path = Path.Combine(_settings.BaseFolder, attachment.Id.ToString());

            if (File.Exists(path))
            {
                using (var fileStream = File.OpenRead(path))
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await _cryptoService.DecryptStreamAsync(fileStream, memoryStream);
                        attachment.Content = memoryStream.ToArray();
                    }
                }
            }

            return attachment;
        }
    }
}

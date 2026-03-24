using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.FileStorage
{
    public class FileRepository : IFileRepository
    {
        private readonly FileSettings _settings;

        public FileRepository(IOptions<FileSettings> options)
        {
            _settings = options?.Value  ?? throw new ArgumentNullException(nameof(options));

            if (!Directory.Exists(_settings.BaseFolder))
            {
                Directory.CreateDirectory(_settings.BaseFolder);
            }
        }

        public async Task<bool> SaveFileAsync(Attachment attachment)
        {
            var path = Path.Combine(_settings.BaseFolder, attachment.Id.ToString());

            if (File.Exists(path)) return false;

            using (var stream = File.Create(path))
            {
                await stream.WriteAsync(attachment.Content);
                return true;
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
                        await fileStream.CopyToAsync(memoryStream);
                        attachment.Content = memoryStream.ToArray();
                    }
                }
            }

            return attachment;
        }
    }
}

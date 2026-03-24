using AirCanada.eHR.Onboarding.Entities.Checklist;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.FileStorage
{
    public interface IFileRepository
    {
        Task<Attachment> GetFileBytesAsync(Attachment attachment);

        Task<bool> SaveFileAsync(Attachment attachment);

        void DeleteFile(Attachment attachment);
    }
}

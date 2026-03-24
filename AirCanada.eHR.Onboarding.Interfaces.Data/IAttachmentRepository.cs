using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Data
{
    public interface IAttachmentRepository
    {
        IUnitOfWork UnitOfWork { get; }

        Task<Attachment> GetAttachmentAsync(Guid id);

        Task<IEnumerable<Attachment>> GetAttachmentsAsync(string employeeId, IEnumerable<string> attachmentTypes);

        Task<Attachment> AddAttachmentAsync(Attachment attachment);

        Task<Attachment> UpdateAttachmentAsync(Attachment attachment);

        Task<bool> DeleteAttachmentAsync(Guid id);
    }
}

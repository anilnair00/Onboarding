using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist
{
    public interface IAttachmentService
    {
        Task<IEnumerable<Attachment>> GetAllAsync(string category);

        Task<Attachment> SaveAsync(Attachment attachment);

        Task DeleteAsync(Guid id);
    }
}

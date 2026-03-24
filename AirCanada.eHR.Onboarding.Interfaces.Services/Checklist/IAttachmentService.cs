using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Services.Checklist
{
    public interface IAttachmentService
    {
        Task<Attachment> GetAttachmentAsync(Guid id);

        Task<IEnumerable<Attachment>> GetAllAsync(string employeeId, string category);

        Task<Attachment> SaveAsync(string employeeId, Attachment attachment);

        Task<bool> DeleteAsync(string employeeId, Attachment attachment);
    }
}

using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Services.Checklist
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IAttachmentRepository _repository;
        private readonly IEncryptedFileRepository _fileRepository;

        public AttachmentService(IAttachmentRepository repository, IEncryptedFileRepository fileRepository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _fileRepository = fileRepository ?? throw new ArgumentNullException(nameof(fileRepository));
        }

        public async Task<Attachment?> GetAttachmentAsync(Guid id)
        {
            var attachment = await _repository.GetAttachmentAsync(id);

            return attachment == null ? null : await _fileRepository.GetFileBytesAsync(attachment);
        }

        public async Task<IEnumerable<Attachment>> GetAllAsync(string employeeId, string category)
        {
            var attachmentTypes = AttachmentTypes.GetCodesByCategory(category);
            var attachments = await _repository.GetAttachmentsAsync(employeeId, attachmentTypes);

            foreach (var attachment in attachments)
            {
                await _fileRepository.GetFileBytesAsync(attachment);
            }

            return attachments;
        }

        public async Task<Attachment> SaveAsync(string employeeId, Attachment attachment)
        {
            attachment.EmployeeId = employeeId;

            if (!AttachmentTypes.IsValidCode(attachment.AttachmentType)) return null;

            if (attachment.Id == Guid.Empty)
            {
                attachment = await _repository.AddAttachmentAsync(attachment);
                await _fileRepository.SaveFileAsync(attachment);
            }
            else
            {
                var existing = await _repository.GetAttachmentAsync(attachment.Id);
                if (existing == null || existing.EmployeeId != employeeId) return null;

                attachment = await _repository.UpdateAttachmentAsync(attachment);
                _fileRepository.DeleteFile(attachment);
                await _fileRepository.SaveFileAsync(attachment);
            }

            await _repository.UnitOfWork.SaveChangesAsync();
            return attachment;
        }

        public async Task<bool> DeleteAsync(string employeeId, Attachment attachment)
        {
            var existing = await _repository.GetAttachmentAsync(attachment.Id);
            if (existing == null || existing.EmployeeId != employeeId) return false;

            await _repository.DeleteAttachmentAsync(attachment.Id);
            _fileRepository.DeleteFile(attachment);

            return await _repository.UnitOfWork.SaveChangesAsync();
        }
    }
}

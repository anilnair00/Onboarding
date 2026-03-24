using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AirCanada.eHR.Onboarding.Interfaces.FileStorage;
using AirCanada.eHR.Onboarding.Interfaces.Services.Travel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Services.Travel
{
    public class DependentService : IDependentService
    {
        private readonly IDependentRepository _repository;
        private readonly IAttachmentRepository _attachmentRepository;
        private readonly IEncryptedFileRepository _fileRepository;

        public DependentService(IDependentRepository repository, IAttachmentRepository attachmentRepository, IEncryptedFileRepository fileRepository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _attachmentRepository = attachmentRepository ?? throw new ArgumentNullException(nameof(attachmentRepository));
            _fileRepository = fileRepository ?? throw new ArgumentNullException(nameof(fileRepository));
        }

        public async Task<IEnumerable<Dependent>> GetAllDependentsAsync(string employeeId)
        {
            var dependents = await _repository.GetAllDependentsAsync(employeeId);

            foreach (var dependent in dependents)
            {
                if (dependent?.Attachment != null)
                {
                    dependent.Attachment = await _fileRepository.GetFileBytesAsync(dependent.Attachment);
                }
            }

            return dependents;
        }

        public async Task<bool> AddDependentAsync(string employeeId, Dependent dependent)
        {
            if (!Relations.IsValidCode(dependent.Relation)) return false;

            if (dependent.Attachment != null)
            {
                dependent.Attachment.EmployeeId = employeeId;
                var attachment = await _attachmentRepository.AddAttachmentAsync(dependent.Attachment);

                await _fileRepository.SaveFileAsync(attachment);
                dependent.Attachment.Id = attachment.Id;
            }

            await _repository.SaveDependentAsync(employeeId, dependent);

            return await _repository.UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> UpdateDependentAsync(string employeeId, Dependent dependent)
        {
            if (!Relations.IsValidCode(dependent.Relation)) return false;
            if (dependent.Attachment != null && !AttachmentTypes.IsValidCode(dependent.Attachment.AttachmentType)) return false;

            var existing = (await _repository.GetAllDependentsAsync(employeeId)).FirstOrDefault(d => d.Id == dependent.Id);

            if (dependent.Attachment != null)
            {
                dependent.Attachment.EmployeeId = employeeId;

                if (existing?.Attachment != null && existing.Attachment.Id != dependent.Attachment.Id)
                {
                    dependent.Attachment.Id = existing.Attachment.Id;
                    _fileRepository.DeleteFile(existing.Attachment);
                    await _fileRepository.SaveFileAsync(dependent.Attachment);
    
                    await _attachmentRepository.UpdateAttachmentAsync(dependent.Attachment);
                }
                else
                {
                    var attachment = await _attachmentRepository.AddAttachmentAsync(dependent.Attachment);
                    await _fileRepository.SaveFileAsync(attachment);
                }
            }

            await _repository.SaveDependentAsync(employeeId, dependent);
            return await _repository.UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> DeleteDependentAsync(string employeeId, Guid dependentId)
        {
            var dependents = await _repository.GetAllDependentsAsync(employeeId);
            var dependent = dependents.FirstOrDefault(d => d.Id == dependentId);

            if (dependent == null) return false;

            if (dependent.Attachment != null)
            {
                await _attachmentRepository.DeleteAttachmentAsync(dependent.Attachment.Id);
                _fileRepository.DeleteFile(dependent.Attachment);
            }

            await _repository.DeleteDependentAsync(employeeId, dependentId);

            return await _repository.UnitOfWork.SaveChangesAsync();
        }
    }
}

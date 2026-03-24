using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Attachments
{
    public class AttachmentRepository : IAttachmentRepository
    {
        private readonly IDataRepository<AttachmentDbEntity> _genericRepository;
        private readonly IMapper _mapper;

        public AttachmentRepository(IDataRepository<AttachmentDbEntity> genericRepository, IMapper mapper)
        {
            _genericRepository = genericRepository ?? throw new ArgumentNullException(nameof(genericRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public IUnitOfWork UnitOfWork => _genericRepository;

        public async Task<Attachment> GetAttachmentAsync(Guid id)
        {
            var attachment = (await _genericRepository.Entities
                .Where(a => a.Id == id)
                .ProjectToAsync<AttachmentDbEntity, Attachment>(_mapper))
                .FirstOrDefault();

            return attachment;
        }

        public async Task<IEnumerable<Attachment>> GetAttachmentsAsync(string employeeId, IEnumerable<string> attachmentTypes)
        {
            var attachments = await _genericRepository.Entities
                .Where(at => at.EmployeeId == employeeId)
                .Where(at => attachmentTypes.Contains(at.AttachmentType))
                .ProjectToAsync<AttachmentDbEntity, Attachment>(_mapper);

            return attachments;
        }

        public Task<Attachment> AddAttachmentAsync(Attachment attachment)
        {
            attachment.Id = Guid.NewGuid();
            var dbAttachment = new AttachmentDbEntity
            {
                Id = attachment.Id,
                EmployeeId = attachment.EmployeeId,
                AttachmentType = attachment.AttachmentType,
                FileName = attachment.FileName,
                SubmittedOn = DateTime.UtcNow,
            };

            _genericRepository.Add(dbAttachment);

            return Task.FromResult(attachment);
        }

        public async Task<Attachment> UpdateAttachmentAsync(Attachment attachment)
        {
            var dbAttachment = await _genericRepository.Entities.Where(x => x.Id == attachment.Id && x.EmployeeId == attachment.EmployeeId).FirstOrDefaultAsync();
            if (dbAttachment != null)
            {
                dbAttachment.FileName = attachment.FileName;
                dbAttachment.SubmittedOn = DateTime.UtcNow;

                _genericRepository.Update(dbAttachment);
            }

            return attachment;
        }

        public async Task<bool> DeleteAttachmentAsync(Guid id)
        {
            var attachment = await _genericRepository.Entities.Where(a => a.Id == id).FirstOrDefaultAsync();
            _genericRepository.Delete(attachment);

            return true;
        }
    }
}

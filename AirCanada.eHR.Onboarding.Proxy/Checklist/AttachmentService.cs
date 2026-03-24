using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Checklist
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IHttpService _httpService;

        public AttachmentService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<IEnumerable<Attachment>> GetAllAsync(string category)
        {
            string url = $"api/attachments/{category}";
            var attachments = await _httpService.GetFromJsonAsync<List<Attachment>>(url);
            return attachments;
        }

        public async Task<Attachment> SaveAsync(Attachment attachment)
        {
            string url = $"api/attachments";
            var savedAttachment = await _httpService.PostAsync<Attachment, Attachment>(url, attachment);
            return savedAttachment;
        }

        public async Task DeleteAsync(Guid id)
        {
            string url = $"api/attachments/{id}";
            await _httpService.DeleteAsync(url);
        }
    }
}

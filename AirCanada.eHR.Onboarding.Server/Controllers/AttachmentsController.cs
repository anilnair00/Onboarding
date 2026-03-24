using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Onboarding.Server.Autorization.Admin;
using AirCanada.eHR.Platform.Security.Interfaces.Services;
using AirCanada.eHR.Platform.Security.MVC;
using AirCanada.eHR.Platform.Security.MVC.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Server.Controllers
{
    [Authorize]
    [EHRAuthorization]
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentsController : APIControllerBase
    {
        private readonly IAttachmentService _attachmentService;

        private string EmployeeId => Token.EmployeeProfile.EmployeeId;

        public AttachmentsController(IConfiguration configuration, ITokenService tokenService, IAttachmentService attachmentService) : base(Constants.ApplicationName, configuration, tokenService)
        {
            _attachmentService = attachmentService ?? throw new ArgumentNullException(nameof(attachmentService));
        }

        [HttpGet]
        [Route("{category}")]
        public async Task<IActionResult> GetAllAttachmentsAsync(string category)
        {
            var attachments = await _attachmentService.GetAllAsync(EmployeeId, category);

            return Ok(attachments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAttachmentAsync(Attachment attachment)
        {
            attachment = await _attachmentService.SaveAsync(EmployeeId, attachment);

            return (attachment != null) ? Ok(attachment) as IActionResult : BadRequest();
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateAttachmentAsync(Attachment attachment)
        {
            attachment = await _attachmentService.SaveAsync(EmployeeId, attachment);

            return (attachment != null) ? Ok(attachment) as IActionResult : BadRequest();
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteAttachmentAsync(Attachment attachment)
        {
            var success = await _attachmentService.DeleteAsync(EmployeeId, attachment);

            return success ? Ok() as IActionResult : BadRequest();
        }
    }
}

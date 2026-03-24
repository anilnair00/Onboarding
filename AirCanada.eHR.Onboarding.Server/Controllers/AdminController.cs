using System;
using System.Linq;
using System.Threading.Tasks;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Services.Travel;
using AirCanada.eHR.Onboarding.Server.Autorization.Admin;
using AirCanada.eHR.Platform.EmployeeProfile.Base.Interfaces.Services;
using AirCanada.eHR.Platform.Security.Entities;
using AirCanada.eHR.Platform.Security.Interfaces.Services;
using AirCanada.eHR.Platform.Security.MVC;
using AirCanada.eHR.Platform.Security.MVC.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace AirCanada.eHR.Onboarding.Server.Controllers
{
    [Authorize]
    [EHRAuthorization]
    [AdminAuthorization]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : APIControllerBase
    {
        private readonly ISubmissionService _submissionService;
        private readonly IAttachmentService _attachmentService;
        private readonly IBaseEmployeeProfileService _baseEmployeeProfileService;

        private string EmployeeId => Token.EmployeeProfile.EmployeeId;
        public AdminController(IConfiguration configuration, ITokenService tokenService, ISubmissionService submissionService, IAttachmentService attachmentService, IBaseEmployeeProfileService baseEmployeeProfileService)
            : base(Constants.ApplicationName, configuration, tokenService)
        {
            _submissionService = submissionService ?? throw new ArgumentNullException(nameof(submissionService));
            _attachmentService = attachmentService ?? throw new ArgumentNullException(nameof(attachmentService));
            _baseEmployeeProfileService = baseEmployeeProfileService ?? throw new ArgumentNullException(nameof(baseEmployeeProfileService));
        }
        
        [HttpGet]
        [Route("search")]
        public async Task<IActionResult> SearchAsync([FromQuery]string employeeId)
        {
            var submissions = await _submissionService.SearchAsync(employeeId);

            return Ok(submissions);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetSubmissionAsync([FromRoute]Guid id)
        {
            var submission = await _submissionService.GetSubmissionAsync(id);
            var employees = await _baseEmployeeProfileService.GetNamesAsync(new string[] { submission.EmployeeId });
            submission.Name = employees.SingleOrDefault()?.CommonName;

            return Ok(submission);
        }

        [HttpPost]
        [Route("approve/{id:Guid}")]
        public async Task<IActionResult> ApproveSubmissionAsync([FromRoute]Guid id)
        {
            return Ok(await _submissionService.ApproveSubmissionAsync(id, EmployeeId));
        }

        [HttpGet]
        [Route("attachment/{id:Guid}")]
        public async Task<IActionResult> GetAttachmentAsync(Guid id)
        {
            var attachment = await _attachmentService.GetAttachmentAsync(id);

            return attachment != null ? Ok(attachment) as IActionResult : NotFound();
        }
    }
}

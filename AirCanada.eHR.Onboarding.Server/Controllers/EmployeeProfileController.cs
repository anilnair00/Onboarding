using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Services.Personal;
using AirCanada.eHR.Platform.EmployeeProfile.Base.Entities;
using AirCanada.eHR.Platform.EmployeeProfile.Base.Interfaces.Services;
using AirCanada.eHR.Platform.Security.Interfaces.Services;
using AirCanada.eHR.Platform.Security.MVC;
using AirCanada.eHR.Platform.Security.MVC.Filters;
using AutoMapper;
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
    public class EmployeeProfileController : APIControllerBase
    {
        private readonly IEmployeeProfileService _employeeProfileService;
        private readonly IAttachmentService _attachmentService;
        private readonly IBaseEmployeeProfileService _baseEmployeeProfileService;
        private readonly IMapper _mapper;

        public EmployeeProfileController(
            IConfiguration configuration,
            ITokenService tokenService,
            IEmployeeProfileService employeeProfileService,
            IAttachmentService attachmentService,
            IBaseEmployeeProfileService baseEmployeeProfileService,
            IMapper mapper) : base(Constants.ApplicationName, configuration, tokenService)
        {
            _employeeProfileService = employeeProfileService ?? throw new ArgumentNullException(nameof(employeeProfileService));
            _attachmentService = attachmentService ?? throw new ArgumentNullException(nameof(attachmentService));
            _baseEmployeeProfileService = baseEmployeeProfileService;
            _mapper = mapper;
        }

        private string EmployeeId => Token.EmployeeProfile.EmployeeId;

        [HttpGet]
        public async Task<IActionResult> GetEmployeeProfileAsync()
        {
            var profile = await _employeeProfileService.GetEmployeeProfileAsync(EmployeeId);

            return Ok(profile);
        }

        [HttpGet("Common")]
        public async Task<IActionResult> GetProfileAsync()
        {
            CommonProfile result = new()
            {
                EmployeeId = Token.EmployeeProfile.EmployeeId,
                EmployeeName = Token.EmployeeProfile.CommonName,
                EmployeeEmailId = Token.EmployeeProfile.Email
            };

            BaseEmployeeProfile employeeProfile = await _baseEmployeeProfileService.GetBaseEmployeeProfileAsync(EmployeeId);

            _mapper.Map(employeeProfile, result);

            return Ok(result);
        }

        [HttpPost]
        [Route("marital-status")]
        public async Task<IActionResult> UpdateMaritalStatusAsync([FromBody] string maritalStatus)
        {
            var success = await _employeeProfileService.UpdateMaritalStatusAsync(EmployeeId, maritalStatus);

            return success ? Ok() as IActionResult : BadRequest();
        }

        [HttpPost]
        [Route("marital-status-effective-date")]
        public async Task<IActionResult> UpdateMaritalStatusEffectiveDateAsync([FromBody] DateTime? date)
        {
            var success = await _employeeProfileService.UpdateMaritalStatusEffectiveDateAsync(EmployeeId, date);

            return success ? Ok() as IActionResult : BadRequest();
        }

        [HttpPost]
        [Route("marital-status-document")]
        public async Task<IActionResult> SaveMaritalStatusDocumentAsync([FromBody] Attachment attachment)
        {
            attachment = await _attachmentService.SaveAsync(EmployeeId, attachment);
            var success = (attachment != null) ? await _employeeProfileService.SaveMaritalStatusDocumentAsync(EmployeeId, attachment) : false;

            return success ? Ok(attachment) as IActionResult : BadRequest();
        }

        [HttpPost]
        [Route("card-requested")]
        public async Task<IActionResult> UpdateCardRequestedAsync([FromBody] bool isCardRequested)
        {
            var success = await _employeeProfileService.UpdateCardRequestedAsync(EmployeeId, isCardRequested);

            return success ? Ok() as IActionResult : BadRequest();
        }

        [HttpPost]
        [Route("uniform-required")]
        public async Task<IActionResult> UpdateUniformRequiredAsync([FromBody] bool isUniformRequred)
        {
            var success = await _employeeProfileService.UpdateUniformRequiredAsync(EmployeeId, isUniformRequred);

            return success ? Ok() as IActionResult : BadRequest();
        }
        [HttpPost]
        [Route("new-hire")]
        public async Task<IActionResult> UpdateNewHireAsync([FromBody] bool isNewhire)
        {
            var success = await _employeeProfileService.UpdateNewHireAsync(EmployeeId, isNewhire);

            return success ? Ok() as IActionResult : BadRequest();
        }
    }
}

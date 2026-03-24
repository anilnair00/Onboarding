using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Services.Travel;
using AirCanada.eHR.Platform.Security.Interfaces.Services;
using AirCanada.eHR.Platform.Security.MVC;
using AirCanada.eHR.Platform.Security.MVC.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Server.Controllers
{
    [Authorize]
    [EHRAuthorization]
    [Route("api/[controller]")]
    [ApiController]
    public class DependentsController : APIControllerBase
    {
        private readonly IDependentService _dependentService;
        private readonly ISubmissionService _submissionService;

        public string EmployeeId => Token.EmployeeProfile.EmployeeId;

        public DependentsController(IConfiguration configuration, ITokenService tokenService, IDependentService dependentService, ISubmissionService submissionService)
            : base(Constants.ApplicationName, configuration, tokenService)
        {
            _dependentService = dependentService ?? throw new ArgumentNullException(nameof(dependentService));
            _submissionService = submissionService ?? throw new ArgumentNullException(nameof(submissionService));
        }

        [HttpGet]
        [Route("all")]

        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _dependentService.GetAllDependentsAsync(EmployeeId));
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateAsync(Guid id, Dependent dependent)
        {
            if (id == null || id != dependent.Id) return BadRequest();

            var success = await _dependentService.UpdateDependentAsync(EmployeeId, dependent);

            return success ? Ok(await _dependentService.GetAllDependentsAsync(EmployeeId)) as IActionResult : BadRequest();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(Dependent dependent)
        {
            if (dependent.Id != Guid.Empty) return BadRequest();

            var success = await _dependentService.AddDependentAsync(EmployeeId, dependent);

            return success ? Ok(await _dependentService.GetAllDependentsAsync(EmployeeId)) as IActionResult : BadRequest();
        }

        [HttpPost]
        [Route("submit")]
        public async Task<IActionResult> SubmitAsync()
        {
            var dependents = await _dependentService.GetAllDependentsAsync(EmployeeId);
            var success = await _submissionService.CreateSubmissionAsync(EmployeeId, dependents.Select(d => d.Id).ToList(), true);
            
            return success ? Ok(true) as IActionResult : BadRequest();
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            if (id == null) return BadRequest();

            var success = await _dependentService.DeleteDependentAsync(EmployeeId, id);

            return success ? Ok() as IActionResult : BadRequest();
        }
    }
}

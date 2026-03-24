using AirCanada.eHR.Onboarding.Interfaces.Services.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using AirCanada.eHR.Platform.Security.Interfaces.Services;
using AirCanada.eHR.Platform.Security.MVC;
using AirCanada.eHR.Platform.Security.MVC.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Server.Controllers
{
    [Authorize]
    [EHRAuthorization]
    [Route("api/[controller]")]
    [ApiController]
    public class SectionsController : APIControllerBase
    {
        private readonly ISectionService _sectionService;

        private EmployeeProfile EmployeeProfile => Token.EmployeeProfile;

        public SectionsController(IConfiguration configuration, ITokenService tokenService, ISectionService sectionService)
            : base(Constants.ApplicationName, configuration, tokenService)
        {
            _sectionService = sectionService ?? throw new System.ArgumentNullException(nameof(sectionService));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSectionsAsync()
        {
            var sections = await _sectionService.GetAllSectionsAsync(EmployeeProfile);

            return Ok(sections);
        }
    }
}

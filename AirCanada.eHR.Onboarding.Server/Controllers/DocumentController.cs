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
using System.IO;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Server.Controllers
{
    [Authorize]
    [EHRAuthorization]
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : APIControllerBase
    {
        private string EmployeeId => Token.EmployeeProfile.EmployeeId;

        public DocumentController(IConfiguration configuration, ITokenService tokenService) : base(Constants.ApplicationName, configuration, tokenService)
        {
        }

        [HttpGet("{fileKey}")]
        public IActionResult GetFile(string fileKey)
        {
            string filePath = _configuration[$"ClientConfiguration:{fileKey}"];
            var fullPath = Path.Combine("SecuredFiles", filePath);

            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return File(stream, "application/pdf", $"{fileKey}.pdf");
        }
    }
}

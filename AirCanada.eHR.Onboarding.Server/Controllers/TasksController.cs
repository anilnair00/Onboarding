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
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : APIControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly ITaskProgressService _taskProgressService;

        private EmployeeProfile EmployeeProfile => Token.EmployeeProfile;

        public TasksController(IConfiguration configuration, ITokenService tokenService, ITaskService taskService, ITaskProgressService taskProgressService)
            : base(Constants.ApplicationName, configuration, tokenService)
        {
            _taskService = taskService ?? throw new System.ArgumentNullException(nameof(taskService));
            _taskProgressService = taskProgressService ?? throw new System.ArgumentNullException(nameof(taskProgressService));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasks(EmployeeProfile);

            return Ok(tasks);
        }

        [HttpPost]
        [Route("start")]
        public async Task<IActionResult> StartOnboardingAsync()
        {
            var success = await _taskProgressService.StartOnboardingAsync(EmployeeProfile);
            if (success) return Ok(await _taskService.GetAllTasks(EmployeeProfile));
            else return BadRequest();
        }

        [HttpPost]
        [Route("{id:int}/complete")]
        public async Task<IActionResult> MarkCompleteAsync(int id)
        {
            //temporary: make sure to send an error to the client
            var success = await _taskProgressService.MarkTaskCompletedAsync(EmployeeProfile, id);
            if (success) return Ok(await _taskService.GetAllTasks(EmployeeProfile));
            else return BadRequest();

            //basis for discussion to standardize returned response
            //var success = await _taskProgressService.MarkTaskCompletedAsync(EmployeeId, id);
            //if (success) return new OkObjectResult(new { Id = id });    //Created(..) would be nice too
            //else return new BadRequestObjectResult(new { ErrorType = "Validation", ErrorMessage = "Previous required tasks must be completed first" });

        }

        [HttpPost]
        [Route("{id:int}/uncomplete")]
        public async Task<IActionResult> MarkIncompleteAsync(int id)
        {
            //temporary: make sure to send an error to the client
            var success = await _taskProgressService.MarkTaskIncompleteAsync(EmployeeProfile, id);
            if (success) return Ok(await _taskService.GetAllTasks(EmployeeProfile));
            else return BadRequest();
        }
    }
}

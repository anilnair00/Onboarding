using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Checklist
{
    public class TaskService: ITaskService
    {
        private readonly IHttpService _httpService;

        public TaskService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<List<ChecklistTask>> GetAllTasksAsync()
        {
            string url = $"api/Tasks";
            var tasks = await _httpService.GetFromJsonAsync<List<ChecklistTask>>(url);
            return tasks;
        }
    }
}

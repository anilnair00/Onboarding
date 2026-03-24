using AirCanada.eHR.Core.UI.Interfaces.Proxy.Http;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Checklist
{
    public class TaskProgressService: ITaskProgressService
    {
        private readonly IHttpService _httpService;

        public TaskProgressService(IHttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task<List<ChecklistTask>> MarkTaskCompletedAsync(int taskId)
        {
            string url = $"api/Tasks/{taskId}/complete";
            var tasks = await _httpService.PostAsync<int, List<ChecklistTask>>(url, taskId);
            return tasks;
        }

        public async Task<List<ChecklistTask>> MarkTaskIncompleteAsync(int taskId)
        {
            string url = $"api/Tasks/{taskId}/uncomplete";
            var tasks = await _httpService.PostAsync<int, List<ChecklistTask>>(url, taskId);
            return tasks;
        }

        public async Task<List<ChecklistTask>> StartOnboardingAsync()
        {
            string url = $"api/Tasks/start";
            var tasks = await _httpService.PostAsync<List<ChecklistTask>>(url, null);
            return tasks;
        }
    }
}

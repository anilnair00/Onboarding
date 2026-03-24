using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Helpers
{
    public class SectionData
    {
        public SectionData(string name, List<ChecklistTask> tasks)
        {
            Name = name;
            tasks.ForEach(section => ChecklistTasks.Add(section));
        }

        public string Name { get; set; }
        public List<ChecklistTask> ChecklistTasks { get; set; } = new List<ChecklistTask>();

        public Dictionary<string, ChecklistTask> TasksDataDict => ChecklistTasks.ToDictionary(x => x.Name, x => x);
    }
}

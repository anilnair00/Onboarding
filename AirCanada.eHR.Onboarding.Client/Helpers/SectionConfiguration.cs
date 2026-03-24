using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Helpers
{
    public class SectionConfiguration
    {
        public string Name { get; set; }
        
        public int Id { get; set; }

        public int SortOrder { get; set; }

        public List<TaskConfiguration> AllTasksConfig { get; set; } = new List<TaskConfiguration>();

        public List<TaskConfiguration> EmployeeTypeTasksConfig { get; set; } = new List<TaskConfiguration>();

        public Dictionary<string, TaskConfiguration> TasksDict => EmployeeTypeTasksConfig.ToDictionary(x => x.Name, x => x);

        public SectionConfiguration(string name, int id, int sortOrder, List<TaskConfiguration> tasks)
        {
            Name = name;
            Id = id;
            SortOrder = sortOrder;
            tasks?.ForEach(task => AllTasksConfig.Add(task));
        }
    }
}

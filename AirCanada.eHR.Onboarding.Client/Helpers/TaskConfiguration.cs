using AirCanada.eHR.Onboarding.Entities.Checklist;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Client.Helpers
{
    public class TaskConfiguration: ChecklistTask
    {
        public bool ToComplete { get; set; }

        public List<EmployeeType> EmployeeTypes = new List<EmployeeType>();

        public TaskConfiguration(int id, string name, int sortOrder, List<EmployeeType> employeeTypes, bool toComplete = true, bool isRequired = false, bool isCompleted = false)
        {
            Name = name;
            Id = id;
            SortOrder = sortOrder;
            IsCompleted = isCompleted;
            ToComplete = toComplete;
            employeeTypes?.ForEach(et => EmployeeTypes.Add(et));
            IsRequired = isRequired;
        }
    }

}

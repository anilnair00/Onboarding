using AirCanada.eHR.Onboarding.Data.Checklist.Tasks;
using System;

namespace AirCanada.eHR.Onboarding.Data.Checklist.TaskProgress
{
    public class TaskProgressDbEntity
    {
        public Guid Id { get; set; }

        public int TaskId { get; set; }

        public string EmployeeId { get; set; }

        public DateTime StartedOn { get; set; }

        public DateTime? CompletedOn { get; set; }

        public TaskDbEntity Task { get; set; }
    }
}

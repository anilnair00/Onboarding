using AirCanada.eHR.Onboarding.Data.Checklist.Sections;
using AirCanada.eHR.Onboarding.Data.Checklist.TaskProgress;
using AirCanada.eHR.Onboarding.Data.TaskPopuplations;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Tasks
{
    public class TaskDbEntity
    {
        public int Id { get; set; }

        public int SectionId { get; set; }

        public string Name { get; set; }

        public bool IsRequired { get; set; }

        public int SortOrder { get; set; }

        public bool IsToComplete { get; set; }

        public bool IsActive { get; set; }

        public SectionDbEntity Section { get; set; }

        public List<TaskProgressDbEntity> TaskProgresses { get; set; }

        public List<WhitelistDbEntity> Whitelist { get; set; }

        public List<BlacklistDbEntity> Blacklist { get; set; }
    }
}

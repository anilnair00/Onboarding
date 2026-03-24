using AirCanada.eHR.Onboarding.Data.Checklist.Tasks;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Sections
{
    public class SectionDbEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int SortOrder { get; set; }

        public List<TaskDbEntity> Tasks { get; set; }
    }
}

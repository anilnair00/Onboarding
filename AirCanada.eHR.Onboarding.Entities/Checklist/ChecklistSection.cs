using Newtonsoft.Json;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Entities.Checklist
{
    public class ChecklistSection
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int SortOrder { get; set; }

        [JsonIgnore]
        public Section Section => Sections.FromName(Name);

        public List<ChecklistTask> Tasks { get; set; }
    }
}

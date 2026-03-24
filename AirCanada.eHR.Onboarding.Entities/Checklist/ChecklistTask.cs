using Newtonsoft.Json;

namespace AirCanada.eHR.Onboarding.Entities.Checklist
{
    public class ChecklistTask
    {
        public int Id { get; set; }

        public string SectionName { get; set; }

        public string Name { get; set; }

        public bool IsRequired { get; set; }

        public bool IsToComplete { get; set; }

        public bool IsStarted { get; set; }

        public bool IsCompleted { get; set; }

        public int SortOrder { get; set; }

        public int SectionOrder { get; set; }

        [JsonIgnore]
        public Section Section => Sections.FromName(SectionName);

        [JsonIgnore]
        public SectionTask Task => SectionTasks.FromName(Name);
    }
}

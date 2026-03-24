namespace AirCanada.eHR.Onboarding.Entities.Checklist
{
    public class SectionProgress
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int TotalTasks { get; set; }

        public int CompletedTasks { get; set; }
    }
}

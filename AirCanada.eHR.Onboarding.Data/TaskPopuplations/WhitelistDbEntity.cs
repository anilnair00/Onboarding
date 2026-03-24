using AirCanada.eHR.Onboarding.Data.Checklist.Tasks;

namespace AirCanada.eHR.Onboarding.Data.TaskPopuplations
{
    public class WhitelistDbEntity
    {
        public int Id { get; set; }

        public int TaskId { get; set; }

        public string Country { get; set; }

        public string StateProvince { get; set; }

        public string Union { get; set; }

        public string Branch { get; set; }

        public string Band { get; set; }

        public string Company { get; set; }

        public string PensionPlan { get; set; }

        public string EmploymentStatus { get; set; }

        public string Status { get; set; }

        public string BenefitStatus { get; set; }

        public TaskDbEntity Task { get; set; }
    }
}

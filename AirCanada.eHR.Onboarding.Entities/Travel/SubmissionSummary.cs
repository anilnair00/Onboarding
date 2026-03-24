using System;

namespace AirCanada.eHR.Onboarding.Entities.Travel
{
    public class SubmissionSummary
    {
        public Guid Id { get; set; }

        public string EmployeeId { get; set; }

        public string Name { get; set; }

        public string MaritalStatus { get; set; }

        public DateTime? MaritalStatusEffectiveDate { get; set; }

        public DateTime SubmissionDate { get; set; }

        public int AttachmentCount { get; set; }

        public string Status { get; set; }
    }
}

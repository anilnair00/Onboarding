using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Entities.Travel
{
    public class SubmissionDetails
    {
        public Guid Id { get; set; }

        public string EmployeeId { get; set; }

        public string Name { get; set; }

        public string MaritalStatus { get; set; }

        public DateTime? MaritalStatusEffectiveDate { get; set; }

        public Attachment MaritalStatusDocument { get; set; }

        public DateTime SubmissionDate { get; set; }

        public string Status { get; set; }

        public ICollection<Dependent> Dependents { get; set; }
    }
}

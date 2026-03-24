using AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile;
using System;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Data.Travel.Submissions
{
    public class SubmissionDbEntity
    {
        public Guid Id { get; set; }

        public string EmployeeId { get; set; }

        public DateTime SubmittedOn { get; set; }

        public DateTime? ApprovedOn { get; set; }

        public string ApprovedBy { get; set; }

        public string Status { get; set; }

        public EmployeeProfileDbEntity EmployeeProfile { get; set; }

        public ICollection<SubmissionDependentDbEntity> Dependents { get; set; }
    }
}

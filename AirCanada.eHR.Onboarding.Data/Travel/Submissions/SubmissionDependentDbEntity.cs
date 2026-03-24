using AirCanada.eHR.Onboarding.Data.Travel.Dependents;
using System;

namespace AirCanada.eHR.Onboarding.Data.Travel.Submissions
{
    public class SubmissionDependentDbEntity
    {
        public Guid SubmissionId { get; set; }

        public Guid DependentId { get; set; }

        public DependentDbEntity Dependent { get; set; }
    }
}

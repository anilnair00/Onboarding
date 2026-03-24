using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;

namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class OnboardingProfile
    {
        public string EmployeeId { get; set; }

        public string MaritalStatus { get; set; }

        public DateTime? MaritalStatusEffectiveDate { get; set; }

        public Attachment MaritalStatusDocument { get; set; }

        public bool IsCardRequested { get; set; }

        public bool IsUniformRequired { get; set; }
        public bool IsNewHire { get; set; }
        
    }
}

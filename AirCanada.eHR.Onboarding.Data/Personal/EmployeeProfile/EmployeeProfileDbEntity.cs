using AirCanada.eHR.Onboarding.Data.Checklist.Attachments;
using AirCanada.eHR.Onboarding.Data.Travel.Dependents;
using System;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile
{
    public class EmployeeProfileDbEntity
    {
        public string EmployeeId { get; set; }

        public string MaritalStatus { get; set; }

        public DateTime? MaritalStatusEffectiveDate { get; set; }

        public Guid? MaritalStatusDocumentId { get; set; }

        public bool IsCardRequested { get; set; }

        public bool IsUniformRequired { get; set; }

        public AttachmentDbEntity MaritalStatusDocument { get; set; }

        public ICollection<AttachmentDbEntity> Attachments { get; set; }

        public ICollection<DependentDbEntity> Dependents { get; set; }
        public bool IsNewHire { get; set; }
    }
}

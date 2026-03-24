using AirCanada.eHR.Onboarding.Data.Checklist.Attachments;
using AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;

namespace AirCanada.eHR.Onboarding.Data.Travel.Dependents
{
    public class DependentDbEntity
    {
        public Guid Id { get; set; }

        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Relation { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; }

        public Guid? AttachmentId { get; set; }

        public AttachmentDbEntity Attachment { get; set; }

        public EmployeeProfileDbEntity EmployeeProfile { get; set; }
    }
}

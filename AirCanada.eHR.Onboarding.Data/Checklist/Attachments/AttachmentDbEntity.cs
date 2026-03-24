using AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile;
using System;

namespace AirCanada.eHR.Onboarding.Data.Checklist.Attachments
{
    public class AttachmentDbEntity
    {
        public Guid Id { get; set; }

        public string EmployeeId { get; set; }

        public string AttachmentType { get; set; }

        public DateTime SubmittedOn { get; set; }

        public string FileName { get; set; }

        public EmployeeProfileDbEntity EmployeeProfile { get; set; }
    }
}

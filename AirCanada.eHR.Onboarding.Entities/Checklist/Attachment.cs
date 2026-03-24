using System;
using System.ComponentModel.DataAnnotations;

namespace AirCanada.eHR.Onboarding.Entities.Checklist
{
    public class Attachment
    {
        public Guid Id { get; set; }

        public string EmployeeId { get; set; }

        [Required,StringLength(256)]
        public string FileName { get; set; }

        [Required, StringLength(10)]
        public string AttachmentType { get; set; }

        public byte[] Content { get; set; }
    }
}

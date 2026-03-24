using AirCanada.eHR.Onboarding.Entities.Checklist;
using System;
using System.ComponentModel.DataAnnotations;

namespace AirCanada.eHR.Onboarding.Entities.Travel
{
    public class Dependent
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Name is too long.")]
        public string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Name is too long.")]
        public string MiddleName { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Name is too long.")]
        public string LastName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Relation { get; set; }

        [Required]
        public string Gender { get; set; }

        public Attachment Attachment { get; set; }
    }
}

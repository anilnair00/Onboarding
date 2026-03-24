using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using AirCanada.Core.DataAnnotations;

namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class CommonProfile : BindableBase<CommonProfile>
    {
        [DataMember]
        public string EmployeeId { get; set; }

        [DataMember]
        public string EmployeeName { get; set; }

        [DataMember]
        public string EmployeeEmailId { get; set; }

        [DataMember]
        public string Title { get; set; }

        [DataMember]
        public int ExperienceAtACInMonths { get; set; }

        [DataMember]
        public DateTime? StartDate { get; set; }

        [DataMember]
        public string LongDescription { get; set; }

        [DataMember]
        public string ShortDescription { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }

        [DataMember]
        public DateTime? DateOfBirth { get; set; }

        [DataMember]
        public Address HomeAddress { get; set; }

        [DataMember]
        public EmergencyContact EmergencyContact { get; set; }

        [DataMember]
        public List<Skill> KeyStrengths { get; set; }

        [DataMember]
        public List<Skill> OtherSkills { get; set; }
    }
}

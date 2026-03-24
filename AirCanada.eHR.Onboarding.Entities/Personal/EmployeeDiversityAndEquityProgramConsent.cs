using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using AirCanada.Core.DataAnnotations;

namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class EmployeeDiversityAndEquityProgramConsent : BindableBase<EmployeeDiversityAndEquityProgramConsent>
    {
        [DataMember]
        public string EmployeeId { get; set; }

        [DataMember]
        public List<int> DiversityIds { get; set; }

        [DataMember]
        public bool? ConsentGiven { get; set; }
    }
}

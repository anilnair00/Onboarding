using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;
using AirCanada.Core.DataAnnotations;

namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class ProfileDescription : BindableBase<ProfileDescription>
    {
        [DataMember]
        public string EmployeeId { get; set; }

        [DataMember]
        [Required]
        [StringLength(280)]
        public string Short { get; set; }

        [DataMember]
        public string Long { get; set; }
    }
}

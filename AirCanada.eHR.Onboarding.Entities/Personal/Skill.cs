using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using AirCanada.Core.DataAnnotations;

namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class Skill : BindableBase<Skill>
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Value { get; set; }

        [DataMember]
        public SkillType SkillType { get; set; }
    }
}

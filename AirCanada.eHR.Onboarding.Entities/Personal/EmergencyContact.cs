using AirCanada.Core.DataAnnotations;
using System.Runtime.Serialization;

namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class EmergencyContact : BindableBase<EmergencyContact>
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Relationship { get; set; }
    }
}

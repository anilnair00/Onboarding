using AirCanada.Core.DataAnnotations;
using System.Runtime.Serialization;

namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class Address : BindableBase<Address>
    {
        [DataMember]
        public string Line1 { get; set; }

        [DataMember]
        public string Line2 { get; set; }

        [DataMember]
        public string City { get; set; }

        [DataMember]
        public string Country { get; set; }

        [DataMember]
        public string ProvinceState { get; set; }

        [DataMember]
        public string PostalCode { get; set; }

        public string ShortAddress => $"{Line1}, {City}, {ProvinceState}";
    }
}

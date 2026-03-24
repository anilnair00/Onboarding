using ViewEntities = AirCanada.eHR.Onboarding.Entities.Personal;
using ServiceEntities  = AirCanada.eHR.Platform.EmployeeProfile.Base.Entities;
using AutoMapper;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Server.Mapping
{
    public class CommonMappingProfile  : Profile
    {
        public CommonMappingProfile()
        {
            CreateMap<ServiceEntities.BaseEmployeeProfile, ViewEntities.CommonProfile>()
                .ForMember(ve => ve.StartDate, opt  => opt.MapFrom(se => se.WorkInfo.StartDate))
                .ForMember(ve => ve.DateOfBirth, opt => opt.MapFrom(se => se.BasicInfo.DateOfBirth))
                .ForMember(ve => ve.PhoneNumber, opt => opt.MapFrom(se => se.ContactInfo.Phones.FirstOrDefault(phone => phone.IsPreferred).PhoneNumber))
                .ForMember(ve => ve.EmergencyContact, opt => opt.MapFrom(se => se.ContactInfo.EmergencyContacts.FirstOrDefault(ec => ec.IsPrimary)))
                .ForMember(ve => ve.HomeAddress, opt => opt.MapFrom(se => se.ContactInfo.HomeAddress));

            CreateMap<ServiceEntities.EmergencyContact, ViewEntities.EmergencyContact>()
                .ForMember(ve => ve.Name, opt => opt.MapFrom(se => se.Name))
                .ForMember(ve => ve.Relationship, opt => opt.MapFrom(se => se.Relationship));

            CreateMap<ServiceEntities.Address, ViewEntities.Address>()
                .ForMember(ve => ve.Line1, opt => opt.MapFrom(se => se.Line1))
                .ForMember(ve => ve.Line2, opt => opt.MapFrom(se => se.Line2))
                .ForMember(ve => ve.City, opt => opt.MapFrom(se => se.City))
                .ForMember(ve => ve.Country, opt => opt.MapFrom(se => se.Country))
                .ForMember(ve => ve.ProvinceState, opt => opt.MapFrom(se => se.ProvinceState))
                .ForMember(ve => ve.PostalCode, opt => opt.MapFrom(se => se.PostalCode))
                ;
        }
    }
}

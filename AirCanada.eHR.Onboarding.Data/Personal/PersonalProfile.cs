using AirCanada.eHR.Onboarding.Data.Personal.EmployeeProfile;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AutoMapper;

namespace AirCanada.eHR.Onboarding.Data.Personal
{
    public class PersonalProfile : Profile
    {
        public PersonalProfile()
        {
            CreateMap<EmployeeProfileDbEntity, OnboardingProfile>()
                .ForMember(e => e.EmployeeId, opt => opt.MapFrom(db => db.EmployeeId))
                .ForMember(e => e.MaritalStatus, opt => opt.MapFrom(db => db.MaritalStatus))
                .ForMember(e => e.MaritalStatusEffectiveDate, opt => opt.MapFrom(db => db.MaritalStatusEffectiveDate))
                .ForMember(e => e.MaritalStatusDocument, opt => opt.MapFrom(db => db.MaritalStatusDocument))
                .ForMember(e => e.IsCardRequested, opt => opt.MapFrom(db => db.IsCardRequested))
                .ForMember(e => e.IsUniformRequired, opt => opt.MapFrom(db => db.IsUniformRequired))
                .ForMember(e => e.IsNewHire, opt => opt.MapFrom(db => db.IsNewHire))
                ;
        }
    }
}

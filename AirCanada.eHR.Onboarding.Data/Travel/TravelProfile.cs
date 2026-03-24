using AirCanada.eHR.Onboarding.Data.Travel.Dependents;
using AirCanada.eHR.Onboarding.Data.Travel.Submissions;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AutoMapper;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Data.Travel
{
    public class TravelProfile : Profile
    {
        public TravelProfile()
        {
            CreateMap<DependentDbEntity, Dependent>()
                .ForMember(e => e.Id, opt => opt.MapFrom(db => db.Id))
                .ForMember(e => e.FirstName, opt => opt.MapFrom(db => db.FirstName))
                .ForMember(e => e.MiddleName, opt => opt.MapFrom(db => db.MiddleName))
                .ForMember(e => e.LastName, opt => opt.MapFrom(db => db.LastName))
                .ForMember(e => e.DateOfBirth, opt => opt.MapFrom(db => db.DateOfBirth))
                .ForMember(e => e.Relation, opt => opt.MapFrom(db => db.Relation))
                .ForMember(e => e.Gender, opt => opt.MapFrom(db => db.Gender))
                .ForMember(e => e.Attachment, opt => opt.MapFrom(db => db.Attachment));

            CreateMap<SubmissionDbEntity, SubmissionSummary>()
                .ForMember(e => e.Id, opt => opt.MapFrom(db => db.Id))
                .ForMember(e => e.EmployeeId, opt => opt.MapFrom(db => db.EmployeeId))
                .ForMember(e => e.MaritalStatus, opt => opt.MapFrom(db => db.EmployeeProfile.MaritalStatus))
                .ForMember(e => e.MaritalStatusEffectiveDate, opt => opt.MapFrom(db => db.EmployeeProfile.MaritalStatusEffectiveDate))
                .ForMember(e => e.AttachmentCount, opt => opt.MapFrom(db => db.Dependents.Where(sd => sd.Dependent.AttachmentId != null).Select(sd => sd.Dependent.AttachmentId).Distinct().Count() + (db.EmployeeProfile.MaritalStatusDocumentId == null ? 0 : 1)))
                .ForMember(e => e.SubmissionDate, opt => opt.MapFrom(db => db.SubmittedOn))
                .ForMember(e => e.Status, opt => opt.MapFrom(db => db.Status))
                .ForMember(e => e.Name, opt => opt.Ignore());

            CreateMap<SubmissionDbEntity, SubmissionDetails>()
                .ForMember(e => e.Id, opt => opt.MapFrom(db => db.Id))
                .ForMember(e => e.EmployeeId, opt => opt.MapFrom(db => db.EmployeeId))
                .ForMember(e => e.MaritalStatus, opt => opt.MapFrom(db => db.EmployeeProfile.MaritalStatus))
                .ForMember(e => e.MaritalStatusEffectiveDate, opt => opt.MapFrom(db => db.EmployeeProfile.MaritalStatusEffectiveDate))
                .ForMember(e => e.MaritalStatusDocument, opt => opt.MapFrom(db => db.EmployeeProfile.MaritalStatusDocument))
                .ForMember(e => e.SubmissionDate, opt => opt.MapFrom(db => db.SubmittedOn))
                .ForMember(e => e.Status, opt => opt.MapFrom(db => db.Status))
                .ForMember(e => e.Dependents, opt => opt.MapFrom(db => db.Dependents.Select(sd => sd.Dependent)))
                .ForMember(e => e.Name, opt => opt.Ignore());
        }
    }
}

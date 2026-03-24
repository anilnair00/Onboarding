using AirCanada.eHR.Onboarding.Data.Checklist.Attachments;
using AirCanada.eHR.Onboarding.Data.Checklist.Sections;
using AirCanada.eHR.Onboarding.Data.Checklist.Tasks;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Platform.Security.Entities;
using AutoMapper;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Data.Checklist
{
    public class ChecklistProfile : Profile
    {
        public ChecklistProfile()
        {
            string employeeId = null;
            string country = null;
            string provinceState = null;
            string union = null;
            string branch = null;
            string salaryBand = null;
            string companyCode = null;
            string pensionPlan = null;
            string employmentStatus = null;
            string status = null;
            string benefitStatus = null;

            CreateMap<TaskDbEntity, ChecklistTask>()
                .ForMember(e => e.Id, opt => opt.MapFrom(db => db.Id))
                .ForMember(e => e.Name, opt => opt.MapFrom(db => db.Name))
                .ForMember(e => e.SectionName, opt => opt.MapFrom(db => db.Section.Name))
                .ForMember(e => e.IsRequired, opt => opt.MapFrom(db => db.IsRequired))
                .ForMember(e => e.IsToComplete, opt => opt.MapFrom(db => db.IsToComplete))
                .ForMember(e => e.SortOrder, opt => opt.MapFrom(db => db.SortOrder))
                .ForMember(e => e.SectionOrder, opt => opt.MapFrom(db => db.Section.SortOrder))
                .ForMember(e => e.IsStarted, opt => opt.MapFrom(db => db.TaskProgresses.Any(tp => tp.EmployeeId == employeeId && tp.StartedOn != null)))
                .ForMember(e => e.IsCompleted, opt => opt.MapFrom(db => db.TaskProgresses.Any(tp => tp.EmployeeId == employeeId && tp.CompletedOn != null)));

            CreateMap<SectionDbEntity, ChecklistSection>()
                .ForMember(e => e.Id, opt => opt.MapFrom(db => db.Id))
                .ForMember(e => e.Name, opt => opt.MapFrom(db => db.Name))
                .ForMember(e => e.SortOrder, opt => opt.MapFrom(db => db.SortOrder))
                .ForMember(e => e.Tasks, opt => opt.MapFrom(db => db.Tasks.Where(t => t.IsActive)
                .Where(t => t.Whitelist.Any(wl =>
                    (wl.Country == null || wl.Country == country)
                    && (wl.StateProvince == null || wl.StateProvince == provinceState)
                    && (wl.Union == null || wl.Union == union)
                    && (wl.Branch == null || wl.Branch == branch)
                    && (wl.Band == null || wl.Band == salaryBand)
                    && (wl.Company == null || wl.Company == companyCode)
                    && (wl.EmploymentStatus == null || wl.EmploymentStatus == employmentStatus)
                    && (wl.Status == null || wl.Status == status)
                    && (wl.BenefitStatus == null || wl.BenefitStatus == benefitStatus)
                ))
                .Where(t => t.Blacklist.All(bl =>
                    (bl.Country == null || bl.Country != country)
                    && (bl.StateProvince == null || bl.StateProvince != provinceState)
                    && (bl.Union == null || bl.Union != union)
                    && (bl.Branch == null || bl.Branch != branch)
                    && (bl.Band == null || bl.Band != salaryBand)
                    && (bl.Company == null || bl.Company != companyCode)
                    && (bl.EmploymentStatus == null || bl.EmploymentStatus != employmentStatus)
                    && (bl.Status == null || bl.Status != status)
                    && (bl.BenefitStatus == null || bl.BenefitStatus != benefitStatus)
                ))
                ));

            CreateMap<AttachmentDbEntity, Attachment>()
                .ForMember(e => e.Id, opt => opt.MapFrom(db => db.Id))
                .ForMember(e => e.EmployeeId, opt => opt.MapFrom(db => db.EmployeeId))
                .ForMember(e => e.FileName, opt => opt.MapFrom(db => db.FileName))
                .ForMember(e => e.AttachmentType, opt => opt.MapFrom(db => db.AttachmentType))
                .ForMember(e => e.Content, opt => opt.Ignore());
        }
    }
}

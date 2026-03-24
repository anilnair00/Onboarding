using AirCanada.eHR.Onboarding.Client.Helpers;
using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;

using SectionEnum = AirCanada.eHR.Onboarding.Entities.Section;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding.Navigation
{
    public partial class Section
    {
        [Parameter]
        public ChecklistSection ChecklistSection { get; set; }

        [Parameter]
        public bool IsLocked { get; set; }

        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        [Inject]
        public IOptions<LondonProjectMilestones> LondonProjectMilestones { get; set; }

        public string Title => GetLocalizedSectionString("SectionTitle");

        public string Subtitle => GetLocalizedSectionString("SectionSubtitle");

        private string GetLocalizedSectionString(string sectionStringType)
        {
            var allLocalized = Localizer.GetAllStrings();

            var key = $"{ChecklistSection.Section.Code}{sectionStringType}";

            var subtitle = Localizer[key];

            if (DateTime.UtcNow >= DateTime.Parse("2024-02-10"))
            {
                key = $"{key}_LP";
            }

            return allLocalized.Any(l => l.Name == key) ? Localizer[key] : subtitle;
        }

        private readonly string _LockedIcon = "Images/00 General/locked_icon_35x35.svg";
        private readonly string _CompletedIcon = "Images/00 General/complete_icon_35x35.svg";

        private Dictionary<SectionEnum, string> SectionIconDict = new Dictionary<SectionEnum, string>
        {
            { Sections.Start, "Images/00 General/onboarding_icon_35x35.svg" },
            { Sections.Onboarding, "Images/00 General/onboarding_icon_35x35.svg" },
            { Sections.PersonalInformation, "Images/00 General/personalinfo_icon_35x35.svg" },
            { Sections.EmployeeIdCard, "Images/00 General/employeeID_icon_35x35.svg" },
            { Sections.PayInformation, "Images/00 General/payment_icon_35x35.svg" },
            { Sections.BenefitsPrograms, "Images/00 General/benefits_icon_35x35.svg" },
            { Sections.Pension, "Images/00 General/pension_icon_35x35.svg" },
            { Sections.TravelPrivileges, "Images/00 General/travel_icon_35x35.svg" },
            { Sections.Shine,"Images/00 General/shine_icon_35x35.svg"},
            { Sections.Uniform, "Images/00 General/uniform_icon_35x35.svg" },
            { Sections.GovernanceDocuments, "Images/00 General/documents_icon_35x35.svg" },
            { Sections.Completed, "Images/00 General/onboarding_icon_35x35.svg" }
        };

        public int CompletedTasks => ChecklistSection.Tasks.Count(x => x.IsCompleted);
        public int TotalTasks => ChecklistSection.Tasks.Count(x => x.IsToComplete);

        private int PercentProgress => TotalTasks == 0 ? 0 : Convert.ToInt32((CompletedTasks * 1.0 / TotalTasks) * 100);

        private string Icon => IsLocked ? _LockedIcon : (CompletedTasks == TotalTasks && TotalTasks > 0 ? _CompletedIcon : SectionIconDict[ChecklistSection.Section]);

        protected override void OnInitialized()
        {
            base.OnInitialized();
        }
    }
}

using AirCanada.eHR.Onboarding.Client.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Resources;
using AirCanada.eHR.Onboarding.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.BenefitsPrograms.Plans
{
    public partial class BenefitsPlans: SectionDetailBase
    {
        [Inject]
        public IStringLocalizer<SectionResources> SectionLocalizer { get; set; }

        [Inject]
        public IOptions<LondonProjectMilestones> LondonProjectMilestones { get; set; }

        protected override Section Section => Sections.BenefitsPrograms;

        private SectionTask _plan = null;

        private Dictionary<SectionTask, string> _icons = new Dictionary<SectionTask, string>
        {
            { SectionTasks.BetterFitDecisionGuide, "Images/06 benefits/image_benefit_BetterFit-Decision Guide.svg" },
            { SectionTasks.BetterFitSupplementaryHealthPlan, "Images/06 benefits/image_benefit_BetterFit-Supp Health Plan.svg" },
            { SectionTasks.BetterFitDentalPlan, "Images/06 benefits/image_benefit_BetterFit-Dental Plan.svg" },
            { SectionTasks.GroupDisabilityIncomeProtection, "Images/06 benefits/image_benefit_other plans.svg" },
            { SectionTasks.BetterFitLifeAndAccidentalInsurancePlan, "Images/06 benefits/image_benefit_other plans.svg" },
            { SectionTasks.BasicGroupLifeInsurance, "Images/06 benefits/image_benefit_other plans.svg" },
            { SectionTasks.SupplementalLifeInsurance, "Images/06 benefits/image_benefit_other plans.svg" },
            { SectionTasks.VoluntaryAccidentalDeathDismembermentLossOfUse, "Images/06 benefits/image_benefit_other plans.svg" },
            { SectionTasks.SupplementaryHealthPlan, "Images/06 benefits/image_benefit_BetterFit-Supp Health Plan.svg" },
            { SectionTasks.DentalPlan, "Images/06 benefits/image_benefit_BetterFit-Dental Plan.svg" },
            { SectionTasks.LifeAndAccidentalInsurancePlan, "Images/06 benefits/image_benefit_other plans.svg" },
            { SectionTasks.GroupDisabilityIncomeProtection_CALDA_ACPA, "Images/06 benefits/image_benefit_other plans.svg" },
        };

        private Dictionary<SectionTask, string> _titles = new Dictionary<SectionTask, string>
        {
            { SectionTasks.BetterFitDecisionGuide, "BenefitsPrograms_PlanPopup_ReadEmployeeGuide" },
            { SectionTasks.BetterFitSupplementaryHealthPlan, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook" },
            { SectionTasks.BetterFitDentalPlan, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook"},
            { SectionTasks.GroupDisabilityIncomeProtection, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook" },
            { SectionTasks.BetterFitLifeAndAccidentalInsurancePlan, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook" },
            { SectionTasks.BasicGroupLifeInsurance, "BenefitsPrograms_PlanPopup_EnrolmentForm" },
            { SectionTasks.SupplementalLifeInsurance, "BenefitsPrograms_PlanPopup_EnrolmentForm"},
            { SectionTasks.VoluntaryAccidentalDeathDismembermentLossOfUse, "BenefitsPrograms_PlanPopup_EnrolmentForm" },
            { SectionTasks.SupplementaryHealthPlan, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook" },
            { SectionTasks.DentalPlan, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook"},
            { SectionTasks.LifeAndAccidentalInsurancePlan, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook" },
            { SectionTasks.GroupDisabilityIncomeProtection_CALDA_ACPA, "BenefitsPrograms_PlanPopup_ReadEmployeeHandbook" },
        };
        private bool IsBetterFit(SectionTask plan)
        {
            return
                plan == SectionTasks.BetterFitDecisionGuide
                || plan == SectionTasks.BetterFitSupplementaryHealthPlan
                || plan == SectionTasks.BetterFitDentalPlan;
        }

        public void OnModalCancel()
        {
            _plan = null;
        }

        void OnShowPlanInfo(SectionTask plan)
        {
            _plan = plan;
        }

        public string GetTitle(SectionTask plan)
        {
            return _titles[plan];
        }
    }
}

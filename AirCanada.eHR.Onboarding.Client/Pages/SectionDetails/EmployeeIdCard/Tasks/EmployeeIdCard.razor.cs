using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Entities;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.EmployeeIdCard.Tasks
{
    public partial class EmployeeIdCard: ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.EmployeeIdCard;
    }
}

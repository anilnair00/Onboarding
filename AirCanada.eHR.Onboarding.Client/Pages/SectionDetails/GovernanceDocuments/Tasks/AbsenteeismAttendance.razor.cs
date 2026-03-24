using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Entities;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.GovernanceDocuments.Tasks
{
    public partial class AbsenteeismAttendance : ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.AbsenteeismAndAttendanceStandards;
    }
}

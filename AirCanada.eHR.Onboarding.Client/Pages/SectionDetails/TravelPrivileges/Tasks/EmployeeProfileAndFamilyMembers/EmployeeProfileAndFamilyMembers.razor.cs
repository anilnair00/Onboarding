using AirCanada.eHR.Core.UI.Modals;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.TravelPrivileges.Tasks.EmployeeProfileAndFamilyMembers
{
    public partial class EmployeeProfileAndFamilyMembers : ChecklistTaskBase
    {
        [Inject]
        public IDependentService DependentService { get; set; }

        [Inject]
        public IEmployeeProfileService EmployeeProfileService { get; set; }

        [Inject]
        public IAttachmentService AttachmentService { get; set; }

        protected override SectionTask SectionTask => SectionTasks.EmployeeProfileAndFamilyMembers;

        private bool _isConfirmMembersModalOpened = false;

        private OnboardingProfile EmployeeProfile = new OnboardingProfile();

        private Dependent _familyMember = new Dependent();

        private OkModal OkMaritalStatus { get; set; }

        private List<Dependent> FamilyMembers { get; set; } = new List<Dependent>();

        private bool _isFamilyMemberModalOpen = false;

        public bool IsTaskCompleted
        {
            get
            {
                return IsComplete;
            }
            set
            {
                if (value)
                {
                    if (String.IsNullOrEmpty(EmployeeProfile.MaritalStatus) ||
                        (EmployeeProfile.MaritalStatusDocument == null && 
                            (EmployeeProfile.MaritalStatus == MaritalStatuses.Married.Code || EmployeeProfile.MaritalStatus == MaritalStatuses.CommonLaw.Code)))
                    {
                        OkMaritalStatus.Show();
                    }
                    else
                    {
                        _isConfirmMembersModalOpened = true;
                    }
                }
                else
                {
                    AppState.MarkAsCompletedAsync(ChecklistTask, false).Wait();
                }
            }
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            AppState.OnChange += StateHasChanged;
        }
        
        public override void Dispose()
        {
            base.Dispose();
            AppState.OnChange -= StateHasChanged;
        }

        protected override async Task OnInitializedAsync()
        {
            FamilyMembers = await DependentService.GetAllDependentsAsync();
            EmployeeProfile = await EmployeeProfileService.GetEmployeeProfileAsync();

            await base.OnInitializedAsync();
        }

        public async Task OnMaritalStatusChangeAsync(string status)
        {
            await EmployeeProfileService.UpdateMaritalStatusAsync(status);
            EmployeeProfile.MaritalStatus = status;

            StateHasChanged();
        }

        public async Task OnMaritalStatusEffectiveDateChangeAsync(DateTime? date)
        {
            if (date != null && date.Value != DateTime.MinValue)
            {
                await EmployeeProfileService.UpdateMaritalStatusEffectiveDateAsync(date);
                EmployeeProfile.MaritalStatusEffectiveDate = date;

                StateHasChanged();
            }
        }

        public void OnAddFamilyMember()
        {
            _familyMember = new Dependent { Id = Guid.Empty };
            _isFamilyMemberModalOpen = true;
        }

        public void CancelModal()
        {
            _isFamilyMemberModalOpen = false;
        }

        public void CancelConfirmMembersModal()
        {
            _isConfirmMembersModalOpened = false;
        }

        public async Task OnFamilyMemberSave(Dependent familyMember)
        {
            FamilyMembers = familyMember.Id == Guid.Empty
                ? await DependentService.AddDependentAsync(familyMember)
                : await DependentService.UpdateDependentAsync(familyMember);

            _isFamilyMemberModalOpen = false;
        }

        private async Task OnSubmitMembers()
        {
            var success = await DependentService.SubmitDependentsAsync();

            _isConfirmMembersModalOpened = false;
            await AppState.MarkAsCompletedAsync(ChecklistTask, true);
        }

        private async Task OnFileUploaded(Attachment attachment)
        {
            EmployeeProfile.MaritalStatusDocument = await EmployeeProfileService.SaveMaritalStatusDocumentAsync(attachment);
        }
    }
}

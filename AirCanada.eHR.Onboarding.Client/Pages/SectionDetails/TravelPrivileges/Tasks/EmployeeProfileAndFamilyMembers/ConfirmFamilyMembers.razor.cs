using AirCanada.eHR.Core.UI.Modals;
using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.TravelPrivileges.Tasks.EmployeeProfileAndFamilyMembers
{
    public partial class ConfirmFamilyMembers
    {
        [Inject]
        public IDependentService DependentService { get; set; }

        [Parameter]
        public List<Dependent> FamilyMembers { get; set; }

        [Parameter]
        public EventCallback SubmitMembers { get; set; }

        [Parameter]
        public EventCallback OnModalClose { get; set; }

        [Inject]
        public IStringLocalizer<Resource> Localizer { get; set; }

        private Dependent _familyMember = new Dependent();

        private bool _isFamilyMemberModalOpen = false;

        private string _DeleteMemberName;
        private bool _SubmitEnabled = true;

        public ConfirmDialog DeleteConfirmation { get; set; }


        public void OnEditMember(Dependent familyMember)
        {
            _familyMember = new Dependent
            {
                Id = familyMember.Id,
                FirstName = familyMember.FirstName,
                LastName = familyMember.LastName,
                MiddleName = familyMember.MiddleName,
                DateOfBirth = familyMember.DateOfBirth,
                Relation = familyMember.Relation,
                Gender = familyMember.Gender,
                Attachment = familyMember.Attachment
            };

            _isFamilyMemberModalOpen = true;
        }

        public async Task OnFamilyMemberSave(Dependent familyMember)
        {
            FamilyMembers = familyMember.Id == Guid.Empty
                ? await DependentService.AddDependentAsync(familyMember)
                : await DependentService.UpdateDependentAsync(familyMember);

            _isFamilyMemberModalOpen = false;
        }

        public void OnDeleteMember(Dependent familyMember)
        {
            _familyMember = familyMember;
            _DeleteMemberName = familyMember.FirstName + " " + familyMember.LastName;
            DeleteConfirmation.Show();
        }

        protected async Task OnConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                //placeholder for api call
                await DependentService.DeleteDependentAsync(_familyMember.Id);
                FamilyMembers.Remove(_familyMember);
                _familyMember = new Dependent();
            }
        }

        protected Task OnSubmitMemberAsync()
        {
            _SubmitEnabled = false;
            return SubmitMembers.InvokeAsync(this);
        }

        public void CancelModal()
        {
            _isFamilyMemberModalOpen = false; ;
        }
    }
}

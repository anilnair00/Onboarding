using System;
using System.Threading.Tasks;
using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.PersonalInformation
{
    public partial class PersonalInformation : SectionDetailBase
    {
        [CascadingParameter(Name = CommonUIConstants.EmployeeKeys.EmployeeProfile)]
        public CommonProfile CommonProfile { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IEmployeeProfileService EmployeeProfileService { get; set; }

        protected override Section Section => Sections.PersonalInformation;

        private bool _displayWarningInformationNotUpdated = false;
        private DateTime _lastUpdated;

        private void OnEditRequested()
        {
            _displayWarningInformationNotUpdated = true;
        }

        public async Task RefreshInfoAsync()
        {
            CommonProfile = await EmployeeProfileService.GetCommonEmployeeProfileAsync();
            _displayWarningInformationNotUpdated = false;
        }


        [JSInvokable]
        public async Task OnTabActivated()
        {
            if (_displayWarningInformationNotUpdated)
            {
                _lastUpdated = DateTime.Now;
                await RefreshInfoAsync();
                StateHasChanged();
            }
        }

        protected override async Task OnInitializedAsync()
        {
            await RefreshInfoAsync();
            await JSRuntime.TabActivated(DotNetObjectReference.Create(this));
        }
    }
}

using AirCanada.eHR.Core.UI.Services;
using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Entities.Travel;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Travel;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;
using AirCanada.eHR.Core.UI.Proxy;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Admin;

namespace AirCanada.eHR.Onboarding.Client.Pages.Admin.TravelPrivileges
{
    public partial class Review : IDisposable
    {
        [Inject]
        public ISubmissionService SubmissionService { get; set; }

        [Inject]
        public IAdminService AdminService { get; set; }

        [Inject]
        private IJSRuntime _jsRuntime { get; set; }

        [Inject]
        public UserService UserService { get; set; }

        [Inject]
        public LoadingDisplayService LoadingService { get; set; }

        [Parameter]
        public string SubmissionId { get; set; }

        public SubmissionDetails SubmissionDetails { get; set; }

        protected override void OnInitialized()
        {
            UserService.OnTokenAcquired += StateHasChanged;
        }
        
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();
            await FetchSubmissionDetails();
        }

        private async Task FetchSubmissionDetails(Guid? id = null)
        {
            if (UserService.IsTokenAcquired)
            {
                LoadingService.ToggleDisplay(true, Resource.LoaderText);

                id = id.HasValue ? id : Guid.Parse(SubmissionId);

                SubmissionDetails = await SubmissionService.GetSubmissionAsync(id.Value);
                StateHasChanged();

                LoadingService.ToggleDisplay(false);
            }
        }

        private async Task DownloadFile(Guid id)
        {
            var attachment = await AdminService.GetAttachmentAsync(id);

            await _jsRuntime.SaveAsFile(attachment.FileName, Convert.ToBase64String(attachment.Content));
        }

        public async Task ApproveSubmission()
        {
            await SubmissionService.ApproveSubmissionAsync(SubmissionDetails.Id);

            await FetchSubmissionDetails(SubmissionDetails.Id);
        }

        public void Dispose()
        {
            UserService.OnTokenAcquired -= StateHasChanged;
        }
    }
}

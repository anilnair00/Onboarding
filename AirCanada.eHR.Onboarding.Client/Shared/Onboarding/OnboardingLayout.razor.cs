using System;
using System.Threading.Tasks;
using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Core.UI.Proxy;
using AirCanada.eHR.Core.UI.Services;
using AirCanada.eHR.Onboarding.Client.Helpers;
using AirCanada.eHR.Onboarding.Client.Resources;
using AirCanada.eHR.Onboarding.Client.Services;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Personal;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Personal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;
using CssDisplay = AirCanada.eHR.Core.UI.Helpers.CommonUIConstants.CssDisplay;

namespace AirCanada.eHR.Onboarding.Client.Shared.Onboarding
{
    public partial class OnboardingLayout : IDisposable
    {
        [CascadingParameter(Name = CommonUIConstants.EmployeeKeys.EmployeeProfile)]
        public CommonProfile CommonProfile { get; set; }

        private EmployeeType EmployeeType = EmployeeType.MGMT;

        private bool IsSmall = false;
        private bool IsInitializing = false;
        private bool _IsNavigationVisible = true;
        private bool _IsSectionDetailsVisible = true;
        private string SectionDetailsCss => _IsSectionDetailsVisible ? CssDisplay.ShowClassName : CssDisplay.HideClassName;
        private bool IsBackToNavVisible => IsSmall && _IsSectionDetailsVisible && (AppState.CurrentSection != Sections.Start);
        private string BackToNavCss => IsBackToNavVisible ? CssDisplay.ShowClassName : CssDisplay.HideClassName;

        [Inject]
        public LoadingDisplayService LoadingService { get; set; }

        [Inject]
        public AppState AppState { get; set; }

        [Inject]
        public IConfiguration Configuration { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public UserService UserService { get; set; }

        [Inject]
        public ISectionService SectionService { get; set; }

        [CascadingParameter]
        public Task<AuthenticationState> AuthStateTask { get; set; }

        [Inject]
        public IEmployeeProfileService EmployeeProfileService { get; set; }
        private bool ShowConfirmation { get; set; }
        protected override void OnInitialized()
        {
            AppState.EmployeeType = EmployeeType;
            AppState.OnChange += StateHasChanged;

            UserService.OnTokenAcquired += async () => await LoadSectionDataAsync();
        }
      
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {        
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender && UserService.IsTokenAcquired && !AppState.IsInitialized)
                await LoadSectionDataAsync();
        }

        private async Task LoadSectionDataAsync()
        {
            IsInitializing = true;
            LoadingService.ToggleDisplay(IsInitializing, Resource.LoaderText);

            var sections = await SectionService.GetAllSectionsAsync();
            await AppState.InitializeWithDataAsync(sections, EmployeeType);

            var section = GetSectionToNavigate();

            ManageVisibility(section);
            
            IsInitializing = false;
            LoadingService.ToggleDisplay(IsInitializing);

            var profile = await EmployeeProfileService.GetEmployeeProfileAsync();
            ShowConfirmation = profile.IsNewHire;
            if (section != AppState.CurrentSection)
            {
                AppState.ChangeCurrentSection(section);
            }
        }

        private Section GetSectionToNavigate()
        {
            var currentPath = NavigationManager.ToBaseRelativePath(NavigationManager.Uri);

            var section = string.IsNullOrEmpty(currentPath) ? AppState.GetFirstIncompleteSection() : Sections.FromCodeIgnoreCase(currentPath);

            return section;
        }

        private void ManageVisibility(Section section)
        {
            if (IsSmall)
            {
                _IsNavigationVisible = section != Sections.Start && section != Sections.Completed;
                _IsSectionDetailsVisible = !_IsNavigationVisible;
            }
            else
            {
                _IsNavigationVisible = true;
                _IsSectionDetailsVisible = true;
            }

            StateHasChanged();
        }

        public void Dispose()
        {
            AppState.OnChange -= StateHasChanged;
        }

        public void OnNavigateToSectionDetail()
        {
            if (IsSmall)
            {
                _IsNavigationVisible = false;
                _IsSectionDetailsVisible = true;
            }
        }

        public void OnBackToNavfromSectionDetails()
        {
            if (IsSmall)
            {
                _IsNavigationVisible = true;
                _IsSectionDetailsVisible = false;
            }
        }

        public void OnMediaQueryChanged(bool isSmall)
        {
            IsSmall = isSmall;
            var sectionName = AppState.CurrentSection;
            ManageVisibility(sectionName);
        }
    }
}

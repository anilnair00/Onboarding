using AirCanada.eHR.Core.UI.Proxy;
using Microsoft.AspNetCore.Components;
using System;

namespace AirCanada.eHR.Onboarding.Client.Pages.Admin
{
    public partial class AdminNavigation : IDisposable
    {
        [Inject]
        public UserService UserService { get; set; }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            UserService.OnTokenAcquired += StateHasChanged;
        }

        public void Dispose()
        {
            UserService.OnTokenAcquired -= StateHasChanged;
        }
    }
}

using AirCanada.eHR.Platform.Security.MVC.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AirCanada.eHR.Onboarding.Server.Autorization.Admin
{
    public class AdminAuthorizationAttribute : TypeFilterAttribute
    {
        public AdminAuthorizationAttribute()
            : base(typeof(AdminAuthorizationFilter)){}
    }
}

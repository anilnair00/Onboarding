using AirCanada.Core.Cryptography;
using AirCanada.eHR.Platform.Security.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Server.Autorization.Admin
{
    public class AdminAuthorizationFilter : IAuthorizationFilter, IFilterMetadata
    {

        private IConfiguration _configuration;

        public AdminAuthorizationFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string text = context.HttpContext.Request.Headers["EHRPlatformSecurityToken"].FirstOrDefault();
            string value = Cryptography.DecryptString(text, _configuration["TokenService:PublicKey"], _configuration["TokenService:PrivateKey"]);
            Token token = JsonConvert.DeserializeObject<Token>(value);

            if (token.EmployeeProfile.UserType != Constants.Admin)
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}

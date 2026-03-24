using AirCanada.Core.Messaging.Interfaces;
using System.Collections.Generic;

namespace AirCanada.eHR.Onboarding.Services.Templates
{
    public class EmployeeTravelProfileEmail : IMailTemplate
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Recipient { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public string Subject { get; set; }
        public IDictionary<string, string> Data { get; set; }
    }
}

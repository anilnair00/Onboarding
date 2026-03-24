using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Interfaces.Proxy.Files
{
    public interface IDocumentService
    {
        Task<string> DownloadDocumentAsync(string fileName);
    }
}

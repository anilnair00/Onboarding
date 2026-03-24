using AirCanada.eHR.Onboarding.Interfaces.Proxy.Files;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Proxy.Files
{
    public class DocumentService : IDocumentService
    {
        private readonly HttpClient _httpClient;

        public DocumentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> DownloadDocumentAsync(string fileName)
        {
            string requestUri = $"api/document/{fileName}";

            var response = await _httpClient.GetAsync(requestUri);
            response.EnsureSuccessStatusCode();

            var byteContent = await response.Content.ReadAsByteArrayAsync();
            var base64Data = Convert.ToBase64String(byteContent);

            return base64Data;
        }
    }
}

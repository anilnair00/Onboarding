using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AirCanada.eHR.Core.UI.Helpers;
using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Client.Properties;
using AirCanada.eHR.Onboarding.Entities;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Interfaces.Proxy.Checklist;
using Microsoft.AspNetCore.Components;
using Tewr.Blazor.FileReader;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.PayInformation.Tasks
{
    public partial class FederalAndProvincialTaxes : ChecklistTaskBase
    {
        [Inject]
        public IFileReaderService FileReaderService { get; set; }

        [Inject]
        public IAttachmentService AttachmentService { get; set; }

        protected override SectionTask SectionTask => SectionTasks.FederalAndProvincialTaxes;

        private string FederalTaxationSite => $"{Constants.FederalTaxationSitePage}{Localization.CurrentLocale}";

        private string QuebecTaxationSite => $"{Constants.QuebecTaxationSitePage}{Localization.CurrentLocale}";

        private string OtherProvinceTaxationSite => $"{Constants.OtherProvinceTaxationSitePage}{Localization.CurrentLocale}";

        private Attachment FederalTaxForm { get; set; }
        private Attachment ProvincialTaxForm { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var attachments = await AttachmentService.GetAllAsync("TaxForms");
            FederalTaxForm = attachments.FirstOrDefault(a => a.AttachmentType == AttachmentTypes.FederalTaxForm.Code);
            ProvincialTaxForm = attachments.FirstOrDefault(a => a.AttachmentType == AttachmentTypes.ProvincialTaxForm.Code);
            base.OnInitialized();
        }

        public async Task UploadFile(ElementReference upload, string uploadCode)
        {
            foreach (var file in await FileReaderService.CreateReference(upload).EnumerateFilesAsync())
            {
                // Read into buffer and act (uses less memory)
                await using (Stream stream = await file.OpenReadAsync())
                {
                    MemoryStream ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    stream.Close();
                    var content = ms.ToArray();
                    ms.Close();

                    var fileInfo = await file.ReadFileInfoAsync();

                    var attachment = new Attachment();
                    attachment.AttachmentType = uploadCode; //TODO: magic string
                    attachment.FileName = fileInfo.Name;    //TODO: make sure file name is not bigger than 256
                    attachment.Content = ms.ToArray();
                    ms.Close();

                    var savedAttachment = await AttachmentService.SaveAsync(attachment);
                    if(uploadCode == AttachmentTypes.FederalTaxForm.Code)
                    {
                        FederalTaxForm = savedAttachment;
                    }
                    else
                    {
                        ProvincialTaxForm = savedAttachment;
                    }
                    StateHasChanged();
                }
            }
        }
    }
}

using System.Threading.Tasks;
using AirCanada.eHR.Core.UI.Forms;
using AirCanada.eHR.Onboarding.Entities.Checklist;
using AirCanada.eHR.Onboarding.Entities.Personal;
using Microsoft.AspNetCore.Components;
using Tewr.Blazor.FileReader;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.TravelPrivileges.Tasks.EmployeeProfileAndFamilyMembers
{
    public partial class UploadMaritalStatusDocument
    {
        [Parameter]
        public MaritalStatus MaritalStatus { get; set; }

        [Parameter]
        public Attachment Attachment { get; set; }

        [Parameter]
        public AttachmentType AttachmentType { get; set; }

        [Parameter]
        public EventCallback<Attachment> OnFileUpload { get; set; }

        [Parameter]
        public bool AllowRewrite { get; set; }

        [Inject]
        public IFileReaderService FileReaderService { get; set; }

        public async Task UploadFile(FileUploadEventArgs args)
        {
            Attachment = new Attachment
            {
                AttachmentType = AttachmentType.Code,
                FileName = args.FileName,
                Content = args.Content,
            };

            await OnFileUpload.InvokeAsync(Attachment);
        }
    }
}

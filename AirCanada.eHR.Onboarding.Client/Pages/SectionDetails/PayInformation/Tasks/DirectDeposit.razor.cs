using AirCanada.eHR.Onboarding.Client.Pages.ChecklistTaskDetails;
using AirCanada.eHR.Onboarding.Entities;
using Radzen;

namespace AirCanada.eHR.Onboarding.Client.Pages.SectionDetails.PayInformation.Tasks
{
    public class PayCheck
    {
        public bool IsCheckingAccount { get; set; } = true;
        public string AccountNumber { get; set; }
        public string InstitutionNumber { get; set; }
        public string BankTransitNumber { get; set; }
        public bool IsTotalPayNet { get; set; } = true;
    }

    public partial class DirectDeposit: ChecklistTaskBase
    {
        protected override SectionTask SectionTask => SectionTasks.DirectDeposit;

        private PayCheck PayCheck = new PayCheck();

        public void OnAccountTypeChanged(bool isCheckingAccount)
        {
            PayCheck.IsCheckingAccount = isCheckingAccount;
        }

        public void OnPaymentTypeChanged(bool isTotalPayNet)
        {
            PayCheck.IsTotalPayNet = isTotalPayNet;
        }

        void OnFileUploadChange(UploadChangeEventArgs args, string name)
        {
        }

    }
}

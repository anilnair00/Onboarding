namespace AirCanada.eHR.Onboarding.Entities.Travel
{
    public class SubmissionStatuses : Enumeration<SubmissionStatuses, SubmissionStatus>
    {
        public static SubmissionStatus Pending = new SubmissionStatus("PENDING", "Pending");
        public static SubmissionStatus Completed = new SubmissionStatus("COMPLETED", "Completed");
    }

    public class SubmissionStatus : EnumerationItem<SubmissionStatus>
    {
        public SubmissionStatus(string code, string name) : base(code, name)
        {
        }
    }
}

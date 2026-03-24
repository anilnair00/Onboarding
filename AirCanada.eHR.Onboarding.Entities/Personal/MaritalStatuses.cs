namespace AirCanada.eHR.Onboarding.Entities.Personal
{
    public class MaritalStatuses : Enumeration<MaritalStatuses, MaritalStatus>
    {
        public static MaritalStatus Single = new MaritalStatus("SINGLE", "Single");
        public static MaritalStatus Married = new MaritalStatus("MARRIED", "Married");
        public static MaritalStatus CommonLaw = new MaritalStatus("C-LAW", "Common Law");
    }

    public class MaritalStatus : EnumerationItem<MaritalStatus>
    {
        public MaritalStatus(string code, string name) : base(code, name)
        {
        }
    }
}

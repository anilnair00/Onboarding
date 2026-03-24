using System.Linq;

namespace AirCanada.eHR.Onboarding.Entities
{
    public class Sections : Enumeration<Sections, Section>
    {
        public static Section Start = new Section(nameof(Start), "Start");
        public static Section Onboarding = new Section(nameof(Onboarding), "Onboarding");
        public static Section PersonalInformation = new Section(nameof(PersonalInformation), "Personal Information");
        public static Section EmployeeIdCard = new Section(nameof(EmployeeIdCard), "Employee ID Card");
        public static Section PayInformation = new Section(nameof(PayInformation), "Pay Information");
        public static Section BenefitsPrograms = new Section(nameof(BenefitsPrograms), "Benefits Program");
        public static Section Pension = new Section(nameof(Pension), "Pension Contribution");
        public static Section TravelPrivileges = new Section(nameof(TravelPrivileges), "Travel Privileges");
        public static Section Shine = new Section(nameof(Shine), "Shine");
        public static Section Uniform = new Section(nameof(Uniform), "Uniform Program");
        public static Section GovernanceDocuments = new Section(nameof(GovernanceDocuments), "Governance Documents");
        public static Section Completed = new Section(nameof(Completed), "Completed");

        public static Section FromCodeIgnoreCase(string code)
        {
            var sections = GetAll();
            return sections.FirstOrDefault(s => s.Code.ToLower() == code.ToLower());
        }
    }

    public class Section : EnumerationItem<Section>
    {
        public Section(string code, string name) : base(code, name)
        {
        }
    }
}

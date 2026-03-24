namespace AirCanada.eHR.Onboarding.Entities.Travel
{
    public class FamilyMemberCategories : Enumeration<FamilyMemberCategories, FamilyMemberCategory>
    {
        public static readonly FamilyMemberCategory Child = new FamilyMemberCategory("Child", "Child");
        public static readonly FamilyMemberCategory NDepChild = new FamilyMemberCategory("NDepChild", "Non-Dependent Child");
        public static readonly FamilyMemberCategory Parent = new FamilyMemberCategory("Parent", "Parent");
        public static readonly FamilyMemberCategory Spouse = new FamilyMemberCategory("Spouse", "Spouse");
    }

    public class FamilyMemberCategory : EnumerationItem<FamilyMemberCategory>
    {
        public FamilyMemberCategory(string code, string name) : base(code, name)
        {

        }
    }
}

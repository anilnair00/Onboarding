using System.Collections.Generic;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Entities.Travel
{
    public class Relations : Enumeration<Relations, Relation>
    {
        public static Relation Daughter = new Relation("DAUGHTER", "Daughter", FamilyMemberCategories.Child);
        public static Relation FosterDaughter = new Relation("FDAUGHTER", "Foster Daughter", FamilyMemberCategories.Child);
        public static Relation FosterSon = new Relation("FSON", "Foster Son", FamilyMemberCategories.Child);
        public static Relation Son = new Relation("SON", "Son", FamilyMemberCategories.Child);
        public static Relation StepChild = new Relation("SCHILD", "Step Child", FamilyMemberCategories.Child);
        public static Relation WardDaughter = new Relation("WDAUGHTER", "Ward Daughter", FamilyMemberCategories.Child);
        public static Relation WardSon = new Relation("WSON", "Ward Son", FamilyMemberCategories.Child);

        public static Relation NonDependentSon = new Relation("NDSON", "Non-Dependent Son", FamilyMemberCategories.NDepChild);
        public static Relation NonDependentDaughter = new Relation("NDDAUGHTER", "Non-Dependent Daughter", FamilyMemberCategories.NDepChild);

        public static Relation Father= new Relation("FATHER", "Father", FamilyMemberCategories.Parent);
        public static Relation Mother = new Relation("MOTHER", "Mother", FamilyMemberCategories.Parent);
        public static Relation StepFather = new Relation("SFATHER", "Step Father", FamilyMemberCategories.Parent);
        public static Relation StepMother = new Relation("SMOTHER", "Step Mother", FamilyMemberCategories.Parent);

        public static Relation CommonLaw= new Relation("CMLAW", "Common Law", FamilyMemberCategories.Spouse);
        public static Relation SameSexSpouse = new Relation("SSPOUSE", "Same Sex Spouse", FamilyMemberCategories.Spouse);
        public static Relation Spouse = new Relation("SPOUSE", "Spouse", FamilyMemberCategories.Spouse);

        public static Dictionary<string, IEnumerable<string>> GetAllByCategory()
        {
            var dictionary = new Dictionary<string, IEnumerable<string>>();

            var grouped = GetAll()
                .GroupBy(r => r.Category)
                .Select(g => new KeyValuePair<FamilyMemberCategory,  IEnumerable<string>>(g.Key, g.Select(r => r.Code)));

            foreach (var group in grouped)
            {
                dictionary.Add(group.Key.Code, group.Value);
            }

            return dictionary;
        }

        public static List<Relation> GetChildRelationsWithBirthCertificateRequired()
        {
            return new List<Relation> { Daughter, Son, StepChild, WardDaughter, WardSon };
        }
    }

    public class Relation : EnumerationItem<Relation>
    {
        public FamilyMemberCategory Category { get; private set; }

        public Relation(string code, string name, FamilyMemberCategory category) : base(code, name)
        {
            Category = category;
        }

    }
}

using System.Collections.Generic;
using System.Linq;

namespace AirCanada.eHR.Onboarding.Entities.Checklist
{
    public class AttachmentTypes : Enumeration<AttachmentTypes, AttachmentType>
    {
        public static AttachmentType MarriageCertificate = new AttachmentType("MARRIAGE", "Marriage Certificate", "MaritalStatus");
        public static AttachmentType BirthCertificate = new AttachmentType("BIRTH", "Birth Certificate", "Family");
        public static AttachmentType AffidavitCommonLaw = new AttachmentType("AFFIDAVIT", "Affidavit of  Common Law", "MaritalStatus");
        public static AttachmentType FederalTaxForm = new AttachmentType("FTAX", "Federal Tax Form", "TaxForms");
        public static AttachmentType ProvincialTaxForm = new AttachmentType("PTAX", "Provincial Tax Form", "TaxForms");

        public static IDictionary<string, IEnumerable<string>> GetAllByCategory()
        {
            var dictionary = new Dictionary<string, IEnumerable<string>>();

            var grouped = GetAll()
                .GroupBy(at => at.Category)
                .Select(g => new KeyValuePair<string, IEnumerable<string>>(g.Key, g.Select(at => at.Code)));

            foreach (var group in grouped)
            {
                dictionary.Add(group.Key, group.Value);
            }

            return dictionary;
        }

        public static IEnumerable<AttachmentType> GetByCategory(string category)
        {
            var types = GetAll()
                .Where(at => at.Category == category)
                .ToList();

            return types;
        }

        public static IEnumerable<string> GetCodesByCategory(string category)
        {
            var codes = GetAll()
                .Where(at => at.Category == category)
                .Select(at => at.Code)
                .ToList();
            
            return codes;
        }

        public static IEnumerable<string> GetCategories()
        {
            var categories = GetAll()
                .Select(at => at.Category)
                .Distinct()
                .ToList();

            return categories;
        }
    }

    public class AttachmentType : EnumerationItem<AttachmentType>
    {
        public string Category { get; private set; }

        public AttachmentType(string code, string name, string category) : base(code, name)
        {
            Category = category;
        }

    }
}

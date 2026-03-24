namespace AirCanada.eHR.Onboarding.Entities
{
    public class KbDocumentTypes : Enumeration<KbDocumentTypes, KbDocumentType>
    {
        public static KbDocumentType Form = new KbDocumentType("FORM", "Form");
        public static KbDocumentType Article = new KbDocumentType("KBDOC", "Article");
    }

    public class KbDocumentType : EnumerationItem<KbDocumentType>
    {
        public KbDocumentType(string code, string name) : base(code, name)
        {
        }
    }
}

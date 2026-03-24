using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AirCanada.eHR.Onboarding.Entities
{
    public abstract class Enumeration<TEnum, TItem>
        where TItem : EnumerationItem<TItem>
        where TEnum: Enumeration<TEnum, TItem>
    {
        public static IEnumerable<TItem> GetAll()
        {
            var enumType = typeof(TEnum);
            var itemType = typeof(TItem);

            var fields = enumType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).Where(f => f.FieldType == itemType);

            return fields.Select(f => f.GetValue(null) as TItem);
        }

        public static TItem FromCode(string code)
        {
            var values = GetAll();

            return values.SingleOrDefault(v => v.Code == code);
        }

        public static TItem FromName(string name)
        {
            var values = GetAll();

            return values.SingleOrDefault(v => v.Name == name);
        }

        public static bool IsValidCode(string code)
        {
            var v = FromCode(code);
            return v != null;
        }

        public static bool IsValidName(string name)
        {
            var v = FromName(name);
            return v != null;
        }
    }
}

using System;

namespace AirCanada.eHR.Onboarding.Entities
{
    public abstract class EnumerationItem<T> : IComparable<T> where T : EnumerationItem<T>
    {
        public string Code { get; private set; }

        public string Name { get; private set; }

        public EnumerationItem(string code, string name)
        {
            Code = code;
            Name = name;
        }

        public int CompareTo(T other)
        {
            return Code.CompareTo(other?.Code);
        }

    }
}

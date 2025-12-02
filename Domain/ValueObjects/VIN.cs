using Dealership.Domain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Domain.ValueObjects
{
    public class VIN : ValueObject
    {
        public string Value { get; private set; } = default!;

        private VIN(string value)
        {
            // Доменна перевірка: VIN має бути 17 символів (стандарт ISO)
            if (string.IsNullOrWhiteSpace(value) || value.Length != 17)
            {
                throw new ArgumentException("VIN must be a 17-character string.", nameof(value));
            }

            Value = value.ToUpperInvariant();
        }

        public static VIN Create(string value) => new(value);

        // Порожній конструктор для EF Core
        private VIN() { }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}

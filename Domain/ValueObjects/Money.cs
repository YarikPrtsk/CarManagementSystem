using Dealership.Domain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Domain.ValueObjects
{
    public class Money : ValueObject
    {
        public decimal Amount { get; private set; }
        public string Currency { get; private set; } = default!;

        private Money(decimal amount, string currency)
        {
            // Тут може бути доменна перевірка:
            if (amount < 0)
            {
                throw new ArgumentException("Amount cannot be negative.", nameof(amount));
            }
            if (string.IsNullOrWhiteSpace(currency))
            {
                throw new ArgumentException("Currency must be specified.", nameof(currency));
            }

            Amount = amount;
            Currency = currency;
        }

        // Фабричний метод для створення
        public static Money Create(decimal amount, string currency) => new(amount, currency);

        // Порожній конструктор для EF Core
        private Money() { }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }

        public override string ToString() => $"{Amount:N2} {Currency}";
    }
}

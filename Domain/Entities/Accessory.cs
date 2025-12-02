using Dealership.Domain.Base;
using Dealership.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Domain.Entities
{
    public class Accessory : AggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public Money Price { get; private set; } = default!;

        // M:M зв'язок: один аксесуар може бути в багатьох замовленнях
        private readonly List<OrderAccessory> _orderAccessories = new();
        public IReadOnlyCollection<OrderAccessory> OrderAccessories => _orderAccessories.AsReadOnly();

        // Порожній конструктор для EF Core
        private Accessory() { }

        public Accessory(Guid id, string name, string description, Money price) : base(id)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Accessory name must be specified.");
            }
            Name = name;
            Description = description;
            Price = price;
        }

        public void UpdatePrice(Money newPrice)
        {
            Price = newPrice;
        }
    }
}

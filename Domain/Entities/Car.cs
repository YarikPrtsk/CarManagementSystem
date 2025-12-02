using Dealership.Domain.Base;
using Dealership.Domain.Enums;
using Dealership.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Domain.Entities
{
    public class Car : AggregateRoot
    {
        public string Manufacturer { get; private set; } = string.Empty;
        public string Model { get; private set; } = string.Empty;
        public int Year { get; private set; }
        public VIN Vin { get; private set; } = default!; // VIN як Value Object
        public Money BasePrice { get; private set; } = default!; // Price як Value Object
        public bool IsAvailable { get; private set; }
        public CarColor Color { get; private set; }
        public TransmissionType Transmission { get; private set; }

        // 1:M зв'язок: один автомобіль може бути в багатьох замовленнях
        private readonly List<Order> _orders = new();
        public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

        // Порожній конструктор для EF Core
        private Car() { }

        public Car(Guid id, string manufacturer, string model, int year, string vinValue, Money price, CarColor color,
        TransmissionType transmission) : base(id)
        {
            // Валідація
            if (string.IsNullOrWhiteSpace(manufacturer) || string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Manufacturer and Model must be specified.");
            }
            if (year < 1900 || year > DateTime.Now.Year + 1)
            {
                throw new ArgumentException("Invalid year.");
            }

            Manufacturer = manufacturer;
            Model = model;
            Year = year;
            Vin = VIN.Create(vinValue); // Створюємо Value Object
            BasePrice = price;
            Color = color;
            Transmission = transmission;
            IsAvailable = true;
        }

        // Метод зміни стану (доменна поведінка)
        public void MarkAsSold()
        {
            if (!IsAvailable)
            {
                // Тут можна кинути DomainException або використати Result Pattern
                throw new InvalidOperationException("Car is already sold.");
            }
            IsAvailable = false;
            // Додати доменну подію: CarSoldEvent
        }
        public void UpdatePrice(Money newPrice)
        {
            if (newPrice.Amount < 0)
                throw new ArgumentException("Price cannot be negative.");

            BasePrice = newPrice;
        }

        public void UpdateDetails(string manufacturer, string model, int year, Money price, CarColor color, TransmissionType transmission)
        {
            if (string.IsNullOrWhiteSpace(manufacturer) || string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Manufacturer and Model must be specified.");
            }
            if (year < 1900 || year > DateTime.Now.Year + 1)
            {
                throw new ArgumentException("Invalid year.");
            }

            Manufacturer = manufacturer;
            Model = model;
            Year = year;
            BasePrice = price;
            Color = color;
            Transmission = transmission;
        }
    }
}

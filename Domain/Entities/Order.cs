using Dealership.Domain.Base;
using Dealership.Domain.Enums;
using Dealership.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Dealership.Domain.Entities
{
    public class Order : AggregateRoot
    {
        public Guid ClientId { get; private set; }
        public Client Client { get; private set; } = default!; // 1:M зв'язок (Client -> Order)

        public Guid CarId { get; private set; }
        public Car Car { get; private set; } = default!; // 1:M зв'язок (Car -> Order)

        public DateTime OrderDate { get; private set; }
        public Money TotalPrice { get; private set; } = default!;
        public OrderStatus Status { get; private set; }

        // M:M зв'язок: містить колекцію проміжних об'єктів
        private readonly List<OrderAccessory> _orderAccessories = new();
        public IReadOnlyCollection<OrderAccessory> OrderAccessories => _orderAccessories.AsReadOnly();

        // Порожній конструктор для EF Core
        private Order() { }

        public Order(Guid id, Guid clientId, Guid carId, DateTime orderDate, Money carPrice) : base(id)
        {
            ClientId = clientId;
            CarId = carId;
            OrderDate = orderDate;
            TotalPrice = carPrice;
            Status = OrderStatus.Draft; // Початковий статус
        }

        // Доменна поведінка: Додавання аксесуара до замовлення
        public void AddAccessory(Accessory accessory)
        {
            if (Status != OrderStatus.Draft)
            {
                throw new InvalidOperationException($"Cannot modify order accessories in status {Status}.");
            }

            if (_orderAccessories.Any(oa => oa.AccessoryId == accessory.Id))
            {
                return;
            }

            var orderAccessory = new OrderAccessory(Id, accessory.Id);
            _orderAccessories.Add(orderAccessory);

            // Оновлення загальної ціни
            TotalPrice = Money.Create(TotalPrice.Amount + accessory.Price.Amount, TotalPrice.Currency);
        }

        // Доменна поведінка: Підтвердження замовлення
        public void ConfirmOrder()
        {
            if (Status == OrderStatus.Draft)
            {
                Status = OrderStatus.Confirmed;
                // Тут можна додати доменну подію OrderConfirmedEvent
            }
            else
            {
                throw new InvalidOperationException($"Cannot confirm order in status {Status}. Only Draft orders can be confirmed.");
            }
        }
        public static Order Create(Guid id, Guid carId, Guid clientId, Money price, DateTime date)
        {
            return new Order(id, clientId, carId, date, price);
        }

        // Доменна поведінка: Скасування замовлення
        public void CancelOrder()
        {
            if (Status == OrderStatus.Completed)
            {
                throw new InvalidOperationException("Cannot cancel an already completed order.");
            }
            if (Status != OrderStatus.Cancelled)
            {
                Status = OrderStatus.Cancelled;
                // Тут можна додати доменну подію OrderCancelledEvent
            }
        }
    }

    // Проміжна сутність для M:M зв'язку
    public class OrderAccessory : Entity
    {
        public Guid OrderId { get; private set; }
        public Order Order { get; private set; } = default!;

        public Guid AccessoryId { get; private set; }
        public Accessory Accessory { get; private set; } = default!;

        // Порожній конструктор для EF Core
        private OrderAccessory() { }

        public OrderAccessory(Guid orderId, Guid accessoryId)
        {
            OrderId = orderId;
            AccessoryId = accessoryId;
        }
    }
}
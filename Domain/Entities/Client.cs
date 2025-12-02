using Dealership.Domain.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Domain.Entities
{
    public class Client : AggregateRoot
    {
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;

        // 1:M зв'язок: один клієнт може мати багато замовлень
        private readonly List<Order> _orders = new();
        public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

        // 1:1 зв'язок (приклад):
        public ContactDetails ContactDetails { get; private set; } = default!;

        // Порожній конструктор для EF Core
        private Client() { }

        public Client(Guid id, string firstName, string lastName, string email, string phone) : base(id)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("First Name and Last Name must be specified.");
            }

            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            // Ініціалізація 1:1 зв'язку
            ContactDetails = new ContactDetails(Guid.NewGuid(), $"Address for {firstName} {lastName}");
        }

        public void UpdateContactInfo(string email, string phone)
        {
            Email = email;
            Phone = phone;
        }
    }

    // Приклад 1:1 сутності
    public class ContactDetails : Entity
    {
        public string Address { get; private set; } = string.Empty;
        // Foreign Key до Client
        public Guid ClientId { get; private set; }
        public Client Client { get; private set; } = default!;

        // Порожній конструктор для EF Core
        private ContactDetails() { }

        public ContactDetails(Guid id, string address) : base(id)
        {
            Address = address;
        }

        public void UpdateAddress(string newAddress)
        {
            Address = newAddress;
        }
    }
}

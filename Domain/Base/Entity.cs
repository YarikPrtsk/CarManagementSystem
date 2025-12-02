using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Domain.Base
{
    public abstract class Entity
    {
        public Guid Id { get; private set; }

        // Захищений конструктор для створення нової сутності
        protected Entity()
        {
            Id = Guid.NewGuid();
        }

        // Захищений конструктор для EF Core (при завантаженні з БД)
        protected Entity(Guid id)
        {
            Id = id;
        }

        // Перевантаження операторів порівняння та Equals
        public override bool Equals(object? obj)
        {
            if (obj is not Entity other)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (GetType() != other.GetType())
            {
                return false;
            }

            // Якщо Id не встановлено (наприклад, перед додаванням в БД), порівнюємо посиланням
            if (Id == Guid.Empty || other.Id == Guid.Empty)
            {
                return false; // Або true, якщо бажаєте, щоб незбережені об'єкти вважалися рівними лише посиланням
            }

            return Id == other.Id;
        }

        public static bool operator ==(Entity? a, Entity? b)
        {
            if (a is null && b is null)
                return true;

            if (a is null || b is null)
                return false;

            return a.Equals(b);
        }

        public static bool operator !=(Entity? a, Entity? b) => !(a == b);

        public override int GetHashCode() => Id.GetHashCode();
    }
}

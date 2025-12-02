using Dealership.Application.Commands.Car;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Dealership.Application.Validators
{
    public class CreateCarCommandValidator : AbstractValidator<CreateCarCommand>
    {
        public CreateCarCommandValidator()
        {
            // Перевірка виробника
            RuleFor(x => x.Manufacturer)
                .NotEmpty().WithMessage("Виробник (Manufacturer) є обов'язковим.")
                .MaximumLength(50).WithMessage("Виробник не може перевищувати 50 символів.");

            // Перевірка моделі
            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Модель є обов'язковою.")
                .MaximumLength(50).WithMessage("Модель не може перевищувати 50 символів.");

            // Перевірка року випуску: від 1900 до наступного року
            RuleFor(x => x.Year)
                .InclusiveBetween(1900, DateTime.Now.Year + 1)
                .WithMessage($"Рік випуску повинен бути між 1900 та {DateTime.Now.Year + 1}.");

            // Перевірка VIN (Value Object валідує формат, тут перевіряємо довжину)
            RuleFor(x => x.VinValue)
                .NotEmpty().WithMessage("VIN-код є обов'язковим.")
                .Length(17).WithMessage("VIN-код повинен містити рівно 17 символів.");

            // Перевірка ціни
            RuleFor(x => x.BasePriceAmount)
                .GreaterThan(0).WithMessage("Ціна повинна бути більшою за нуль.");

            // Перевірка валюти
            RuleFor(x => x.BasePriceCurrency)
                .NotEmpty().WithMessage("Валюта є обов'язковою.")
                .Length(3).WithMessage("Валюта повинна бути 3-літерним кодом (наприклад, UAH).");

            // Перевірка Enums (FluentValidation автоматично перевіряє, чи значення входить у діапазон Enum)
            RuleFor(x => x.Color)
                .IsInEnum().WithMessage("Невірне значення кольору автомобіля.");

            RuleFor(x => x.Transmission)
                .IsInEnum().WithMessage("Невірне значення типу трансмісії.");
        }
    }
}

using Dealership.Application.Commands.Sale;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Validators
{
    public class CreateSaleCommandValidator : AbstractValidator<CreateSaleCommand>
    {
        public CreateSaleCommandValidator()
        {
            RuleFor(x => x.CarId)
                .NotEmpty().WithMessage("ID автомобіля є обов'язковим.");

            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("ID клієнта є обов'язковим.");

            RuleFor(x => x.FinalPriceAmount)
                .GreaterThan(0).WithMessage("Кінцева ціна повинна бути більшою за нуль.");

            RuleFor(x => x.FinalPriceCurrency)
                .NotEmpty().WithMessage("Валюта є обов'язковою.")
                .Length(3).WithMessage("Валюта повинна бути 3-літерним кодом.");
        }
    }
}

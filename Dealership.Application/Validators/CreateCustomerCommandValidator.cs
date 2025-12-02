using Dealership.Application.Commands.Customer;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Validators
{
    public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Customer name is necessary");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Customer second name is necessary");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Customer email is necessary")
                .EmailAddress().WithMessage("Invalid format Email.");

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(15).WithMessage("Too long phone number")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
        }
    }
}

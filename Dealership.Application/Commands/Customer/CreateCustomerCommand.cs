using Dealership.Application.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Commands.Customer
{
    public record CreateCustomerCommand(
        [Required] string FirstName,
        [Required] string LastName,
        [Required] string Email,
        string? PhoneNumber
    ) : IRequest<Result<Guid>>;
}

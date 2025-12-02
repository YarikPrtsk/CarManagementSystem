using Dealership.Application.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Queries
{
    public record CustomerDto(
       Guid Id,
       string FullName,
       string Email,
       string? PhoneNumber
   );

    // Query - об'єкт для запиту інформації
    public record GetCustomerByIdQuery([Required] Guid CustomerId) : IRequest<Result<CustomerDto>>;
}

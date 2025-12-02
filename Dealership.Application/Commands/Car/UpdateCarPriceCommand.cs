using Dealership.Application.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Commands.Car
{
    public record UpdateCarPriceCommand(
       [Required] Guid CarId,
       decimal NewPriceAmount,
       [Required] string NewPriceCurrency
   ) : IRequest<Result>;
}

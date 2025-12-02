using Dealership.Application.Core;
using Dealership.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;


namespace Dealership.Application.Commands.Car
{
    public record CreateCarCommand(
        [Required] string Manufacturer,
        [Required] string Model,
        int Year,
        [Required, MinLength(17), MaxLength(17)] string VinValue,
        decimal BasePriceAmount,
        [Required] string BasePriceCurrency,
        CarColor Color,
        TransmissionType Transmission
    ) : IRequest<Result<Guid>>;
}

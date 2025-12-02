using Dealership.Application.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;


namespace Dealership.Application.Queries
{
    public record CarDto(
        Guid Id,
        string Manufacturer,
        string Model,
        int Year,
        string VinValue,
        decimal BasePriceAmount,
        string BasePriceCurrency,
        string Color,
        string Transmission,
        bool IsAvailable
    );
    public record GetCarByIdQuery([Required] Guid CarId) : IRequest<Result<CarDto>>;
}

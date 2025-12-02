using Dealership.Application.Core;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Commands.Sale
{
    public record CreateSaleCommand(
        [Required] Guid CarId,
        [Required] Guid CustomerId,
        decimal FinalPriceAmount,
        [Required] string FinalPriceCurrency
    ) : IRequest<Result<Guid>>;
}

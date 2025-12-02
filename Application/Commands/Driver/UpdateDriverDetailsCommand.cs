using Application.Abstractions;
namespace Application.Commands.Driver
{
    public record UpdateDriverDetailsCommand(
            Guid DriverId,
            string FirstName,
            string LastName,
            string LicenseNumber) : IRequest<bool>;
}
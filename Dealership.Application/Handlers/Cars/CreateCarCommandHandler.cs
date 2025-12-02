using Dealership.Application.Commands.Car;
using Dealership.Application.Core;
using Dealership.Domain.Repositories;
using Dealership.Domain.ValueObjects;
using Dealership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;



namespace Dealership.Application.Handlers.Cars
{
    public class CreateCarCommandHandler : IRequestHandler<CreateCarCommand, Result<Guid>>
    {
        private readonly ICarRepository _carRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCarCommandHandler(ICarRepository carRepository, IUnitOfWork unitOfWork)
        {
            _carRepository = carRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateCarCommand request, CancellationToken cancellationToken)
        {
            // 1. Перевірка на унікальність VIN (Доменне правило)
            var existingCar = await _carRepository.GetByVinAsync(request.VinValue);
            if (existingCar != null)
            {
                return Result<Guid>.Failure(new Error("Car.DuplicateVin", $"Car with VIN {request.VinValue} already exists."));
            }

            try
            {
                // 2. Створення Value Objects
                var price = Money.Create(request.BasePriceAmount, request.BasePriceCurrency);

                // 3. Створення нової сутності (Car Entity)
                var car = new Car(
                    Guid.NewGuid(),
                    request.Manufacturer,
                    request.Model,
                    request.Year,
                    request.VinValue,
                    price,
                    request.Color,
                    request.Transmission
                );

                // 4. Додавання в Репозиторій
                _carRepository.Add(car);

                // 5. Збереження змін (Unit of Work)
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // 6. Успіх
                return Result<Guid>.Success(car.Id);
            }
            catch (ArgumentException ex)
            {
                // Обробка помилок доменних правил (наприклад, невірний VIN або від'ємна ціна)
                return Result<Guid>.Failure(new Error("Car.DomainValidation", ex.Message));
            }
        }
    }
}

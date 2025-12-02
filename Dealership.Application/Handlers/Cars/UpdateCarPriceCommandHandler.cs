using Dealership.Application.Commands.Car;
using Dealership.Application.Core;
using Dealership.Domain.Repositories;
using Dealership.Domain.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Handlers.Cars
{
    public class UpdateCarPriceCommandHandler : IRequestHandler<UpdateCarPriceCommand, Result>
    {
        private readonly ICarRepository _carRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCarPriceCommandHandler(ICarRepository carRepository, IUnitOfWork unitOfWork)
        {
            _carRepository = carRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateCarPriceCommand request, CancellationToken cancellationToken)
        {
            // 1. Отримання сутності
            var car = await _carRepository.GetByIdAsync(request.CarId);
            if (car == null)
            {
                return Result.Failure(Error.NotFound);
            }

            try
            {
                // 2. Створення нового Value Object ціни
                var newPrice = Money.Create(request.NewPriceAmount, request.NewPriceCurrency);

                // 3. Доменний метод для зміни стану
                car.UpdatePrice(newPrice);

                // 4. Збереження змін
                _carRepository.Update(car);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Success();
            }
            catch (ArgumentException ex)
            {
                // Обробка помилок Value Object (наприклад, від'ємна ціна)
                return Result.Failure(new Error("Car.InvalidPrice", ex.Message));
            }
        }
    }
}

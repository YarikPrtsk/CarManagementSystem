using Dealership.Application.Commands.Sale;
using Dealership.Application.Core;
using Dealership.Domain.Entities;
using Dealership.Domain.Repositories;
using Dealership.Domain.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dealership.Application.Abstractions;

namespace Dealership.Application.Handlers.Sale
{
    public class CreateSaleCommandHandler : IRequestHandler<CreateSaleCommand, Result<Guid>>
    {
        private readonly IOrderRepository _saleRepository;
        private readonly ICarRepository _carRepository;
        private readonly IClientRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateSaleCommandHandler(
            IOrderRepository saleRepository,
            ICarRepository carRepository,
            IClientRepository customerRepository,
            IUnitOfWork unitOfWork,
            IDateTimeProvider dateTimeProvider)
        {
            _saleRepository = saleRepository;
            _carRepository = carRepository;
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<Result<Guid>> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
        {
            // 1. Перевірка існування та доступності авто
            var car = await _carRepository.GetByIdAsync(request.CarId);
            if (car == null)
            {
                return Result<Guid>.Failure(Error.NotFound);
            }

            if (!car.IsAvailable)
            {
                return Result<Guid>.Failure(new Error("Sale.CarUnavailable", $"Автомобіль {car.Model} вже проданий."));
            }

            // 2. Перевірка існування клієнта
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
            if (customer == null)
            {
                return Result<Guid>.Failure(new Error("Sale.CustomerNotFound", $"Клієнт з ID {request.CustomerId} не знайдений."));
            }

            // 3. Створення Value Object та сутності
            var finalPrice = Money.Create(request.FinalPriceAmount, request.FinalPriceCurrency);

            var sale = Order.Create(
                Guid.NewGuid(),
                car.Id,
                customer.Id,
                finalPrice,
                _dateTimeProvider.UtcNow // Використовуємо абстракцію часу
            );

            // 4. Зміна стану авто (доменна логіка: авто більше не доступне)
            car.MarkAsSold();

            // 5. Збереження
            _saleRepository.Add(sale);
            _carRepository.Update(car);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(sale.Id);
        }
    }
}

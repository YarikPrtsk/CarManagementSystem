using Dealership.Application.Commands.Customer;
using Dealership.Application.Core;
using Dealership.Domain.Entities;
using Dealership.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Handlers.Customer
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<Guid>>
    {
        private readonly IClientRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCustomerCommandHandler(IClientRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            // Перевірка на унікальність email (припускаємо, що це доменне правило)
            var existingCustomer = await _customerRepository.GetByEmailAsync(request.Email);
            if (existingCustomer != null)
            {
                return Result<Guid>.Failure(new Error("Customer.DuplicateEmail", $"Клієнт з email {request.Email} вже існує."));
            }

            // Створення сутності
            var customer = new Dealership.Domain.Entities.Client(
                Guid.NewGuid(),
                request.FirstName,
                request.LastName,
                request.Email,
                request.PhoneNumber);

            _customerRepository.Add(customer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(customer.Id);
        }
    }
}

using Dealership.Application.Core;
using Dealership.Application.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dealership.Domain.Repositories;

namespace Dealership.Application.Handlers.Customer
{
    public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
    {
        private readonly IClientRepository _customerRepository;

        // Тут ми не використовуємо UnitOfWork, оскільки не змінюємо стан
        public GetCustomerByIdQueryHandler(IClientRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);

            if (customer == null)
            {
                return Result<CustomerDto>.Failure(Error.NotFound);
            }
            var customerDto = new CustomerDto(
                customer.Id,
                $"{customer.FirstName} {customer.LastName}",
                customer.Email,
                customer.Phone
            );

            return Result<CustomerDto>.Success(customerDto);
        }
    }
}

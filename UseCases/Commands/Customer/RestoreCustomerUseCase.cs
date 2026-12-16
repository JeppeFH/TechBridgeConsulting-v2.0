using Domain;
using Facade.Commands.Customer;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Customer;

public class RestoreCustomerUseCase : IRestoreCustomerUseCase
{
    private readonly ICustomerRepository _customerRepository;

    public RestoreCustomerUseCase(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task Execute(Guid customerId)
    {
        CustomerEntity? customer = await _customerRepository.GetById(customerId);

        if (customer is null)
        {
            throw new InvalidOperationException("Kunden findes ikke.");
        }

        customer.Restore();
        await _customerRepository.Update(customer);
    }
}

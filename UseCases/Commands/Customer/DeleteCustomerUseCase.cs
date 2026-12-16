using Domain;
using Facade.Commands.Customer;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Customer;

/* Soft delete. Kunden skjules, men bevares så gamle bookinger stadig kan vise den */
public class DeleteCustomerUseCase : IDeleteCustomerUseCase
{
    private readonly ICustomerRepository _customerRepository;

    public DeleteCustomerUseCase(ICustomerRepository customerRepository)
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

        customer.Delete();
        await _customerRepository.Update(customer);
    }
}

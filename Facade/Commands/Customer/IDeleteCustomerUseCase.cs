namespace Facade.Commands.Customer;

public interface IDeleteCustomerUseCase
{
    Task Execute(Guid customerId);
}

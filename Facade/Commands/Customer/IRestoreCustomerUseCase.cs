namespace Facade.Commands.Customer;

public interface IRestoreCustomerUseCase
{
    Task Execute(Guid customerId);
}

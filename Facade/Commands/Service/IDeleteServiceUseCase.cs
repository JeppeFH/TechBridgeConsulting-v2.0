namespace Facade.Commands.Service;

public interface IDeleteServiceUseCase
{
    Task Execute(Guid serviceId);
}

namespace Facade.Commands.Service;

public interface IRestoreServiceUseCase
{
    Task Execute(Guid serviceId);
}


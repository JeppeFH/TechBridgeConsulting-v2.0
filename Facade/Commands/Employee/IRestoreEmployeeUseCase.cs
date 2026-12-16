namespace Facade.Commands.Employee;

public interface IRestoreEmployeeUseCase
{
    Task Execute(Guid employeeId);
}

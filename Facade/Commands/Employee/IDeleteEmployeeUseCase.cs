namespace Facade.Commands.Employee;

public interface IDeleteEmployeeUseCase
{
    Task Execute(Guid employeeId);
}

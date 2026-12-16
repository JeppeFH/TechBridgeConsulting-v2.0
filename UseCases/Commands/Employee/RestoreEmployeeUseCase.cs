using Domain;
using Facade.Commands.Employee;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Employee;

public class RestoreEmployeeUseCase : IRestoreEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;

    public RestoreEmployeeUseCase(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task Execute(Guid employeeId)
    {
        EmployeeEntity? employee = await _employeeRepository.GetById(employeeId);

        if (employee is null)
        {
            throw new InvalidOperationException("Medarbejder findes ikke.");
        }

        employee.Restore();
        await _employeeRepository.Update(employee);
    }
}

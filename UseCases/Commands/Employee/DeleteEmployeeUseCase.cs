using Domain;
using Facade.Commands.Employee;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Employee;

public class DeleteEmployeeUseCase : IDeleteEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;

    public DeleteEmployeeUseCase(IEmployeeRepository employeeRepository)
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

        employee.Delete();
        await _employeeRepository.Update(employee);
    }
}

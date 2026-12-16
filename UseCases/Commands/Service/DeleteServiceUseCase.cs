using Domain;
using Facade.Commands.Service;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Service;

/* Soft delete. Ydelsen skjules, men bevares, så gamle bookinger, kampagner og kompetencer stadig virker */
public class DeleteServiceUseCase : IDeleteServiceUseCase
{
    private readonly IServiceRepository _serviceRepository;

    public DeleteServiceUseCase(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task Execute(Guid serviceId)
    {
        ServiceEntity? service = await _serviceRepository.GetByIdAsync(serviceId);

        if (service is null)
        {
            throw new InvalidOperationException("Ydelsen findes ikke.");
        }

        service.Delete();
        await _serviceRepository.UpdateAsync(service);
    }
}

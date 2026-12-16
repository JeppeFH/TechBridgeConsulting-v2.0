using Domain;
using Facade.Commands.Service;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Service;

/* Gendanner en slettet ydelse, så den igen kan bookes */
public class RestoreServiceUseCase : IRestoreServiceUseCase
{
    private readonly IServiceRepository _serviceRepository;

    public RestoreServiceUseCase(IServiceRepository serviceRepository)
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

        service.Restore();
        await _serviceRepository.UpdateAsync(service);
    }
}

using Facade.Commands.Campaign;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Campaign;

/* Hård sletning. Bookinger gemmer rabatbeskrivelsen som tekst så de påvirkes ikke */
public class DeleteCampaignUseCase : IDeleteCampaignUseCase
{
    private readonly ICampaignRepository _campaignRepository;

    public DeleteCampaignUseCase(ICampaignRepository campaignRepository)
    {
        _campaignRepository = campaignRepository;
    }

    public async Task ExecuteAsync(Guid campaignId)
    {
        await _campaignRepository.DeleteAsync(campaignId);
    }
}

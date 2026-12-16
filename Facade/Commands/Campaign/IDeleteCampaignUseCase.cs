namespace Facade.Commands.Campaign;

public interface IDeleteCampaignUseCase
{
    Task ExecuteAsync(Guid campaignId);
}

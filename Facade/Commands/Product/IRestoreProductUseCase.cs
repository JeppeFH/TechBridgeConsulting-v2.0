namespace Facade.Commands.Product;

public interface IRestoreProductUseCase
{
    Task Execute(Guid productId);
}

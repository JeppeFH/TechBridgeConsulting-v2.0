namespace Facade.Commands.Product;

public interface IDeleteProductUseCase
{
    Task Execute(Guid productId);
}

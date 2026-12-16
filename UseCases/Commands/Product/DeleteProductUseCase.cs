using Domain;
using Facade.Commands.Product;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Product;

/* Soft delete. Produktet skjules, men bevares, så gamle bookinger stadig kan vise det */
public class DeleteProductUseCase : IDeleteProductUseCase
{
    private readonly IProductRepository _productRepository;

    public DeleteProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Execute(Guid productId)
    {
        ProductEntity? product = await _productRepository.GetById(productId);

        if (product is null)
        {
            throw new InvalidOperationException("Produktet findes ikke.");
        }

        product.Delete();
        await _productRepository.Update(product);
    }
}

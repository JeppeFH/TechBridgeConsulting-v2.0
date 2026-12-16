using Domain;
using Facade.Commands.Product;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Product;

/* Gendanner et slettet produkt, så det igen kan vælges på bookinger */
public class RestoreProductUseCase : IRestoreProductUseCase
{
    private readonly IProductRepository _productRepository;

    public RestoreProductUseCase(IProductRepository productRepository)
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

        product.Restore();
        await _productRepository.Update(product);
    }
}

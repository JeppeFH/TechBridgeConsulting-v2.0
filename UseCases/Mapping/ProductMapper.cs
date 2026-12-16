using Domain;
using Facade.DTO.Product;

namespace UseCases.Mapping;

/* Konvertere domæne-entiteten til DTO'en i Facade som UI modtager */
// Holder det et sted, så alle queries returneres i samme format.
internal static class ProductMapper
{
    public static ReadProductDto ToDto(ProductEntity product)
    {
        return new ReadProductDto
        {
            ProductId = product.ProductId,
            ProductNumber = product.ProductNumber,
            Name = product.Name,
            Price = product.Price,

            IsDeleted = product.IsDeleted
        };
    }
}

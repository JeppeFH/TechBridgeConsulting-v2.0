using Facade.DTO.Product;

namespace Facade.Queries.Product;
public interface IGetAllProductsQuery
{
    Task<List<ReadProductDto>> Execute();
}

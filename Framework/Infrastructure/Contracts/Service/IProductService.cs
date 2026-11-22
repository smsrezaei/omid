

using Infrastructure.Shared.Dto.Product;

namespace Infrastructure.Contracts.Service;

public interface IProductService : IGenericService<ProductRequestDto, ProductResponseDto>
{
}

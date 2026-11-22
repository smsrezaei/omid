using AutoMapper;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.Person;
using Infrastructure.Shared.Dto.Product;
using Repository.ECommerce;
using Repository.ECommerce.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Product;

public class ProductService : GenericService.GenericService<ProductRequestDto, ProductResponseDto, Entities.Models.ECommerce.Product>, IProductService
{
    public ProductService(IECommerceUnitOfWork EcommerceUnitOfWork, IMapper mapper) : base(EcommerceUnitOfWork, mapper)
    {
        _ECommerceUnitOfWork = EcommerceUnitOfWork;
        _mapper = mapper;
        _repository = new ProductRepository(_ECommerceContext);
    }


}

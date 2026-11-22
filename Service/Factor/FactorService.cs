using AutoMapper;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.FactorDto;
using Infrastructure.Shared.Dto.Product;
using Repository.ECommerce;
using Repository.ECommerce.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Factor;

public class FactorService : GenericService.GenericService<FactorRequestDto, FactorResponseDto, Entities.Models.ECommerce.Factor>, IFactorService
{
    public FactorService(IECommerceUnitOfWork ECommerceUnitOfWork, IMapper mapper) : base(ECommerceUnitOfWork, mapper)
    {
        _ECommerceUnitOfWork = ECommerceUnitOfWork;
        _mapper = mapper;
        _repository = new FactorRepository(_ECommerceContext);
    }

}

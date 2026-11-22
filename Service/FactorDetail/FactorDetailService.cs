using AutoMapper;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto.FactorDetail;
using Infrastructure.Shared.Dto.FactorDto;
using Repository.ECommerce;
using Repository.ECommerce.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.FactorDetail;

public class FactorDetailService : GenericService.GenericService<FactorDetailRequestDto, FactorDetailResponseDto, Entities.Models.ECommerce.FactorDetail>, IFactorDetailService
{
    public FactorDetailService(IECommerceUnitOfWork ECommerceUnitOfWork, IMapper mapper) : base(ECommerceUnitOfWork, mapper)
    {
        _ECommerceUnitOfWork = ECommerceUnitOfWork;
        _mapper = mapper;
        _repository = new FactorDetailRepository(_ECommerceContext);
    }

}

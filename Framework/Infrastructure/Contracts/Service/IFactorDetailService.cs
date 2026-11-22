
using Infrastructure.Shared.Dto.FactorDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface IFactorDetailService : IGenericService<FactorDetailRequestDto, FactorDetailResponseDto>
{
}

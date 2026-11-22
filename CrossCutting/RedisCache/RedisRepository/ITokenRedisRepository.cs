using Infrastructure.Common.RedisCache.Contract;
using Infrastructure.Shared.Dto;
using Infrastructure.Shared.Dto.Permission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisCache.RedisRepository;

public interface ITokenRedisRepository : ITypeBaseRepository<TokenDto>
{
}



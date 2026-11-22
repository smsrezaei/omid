using Infrastructure.Common.RedisCache.Context;
using Infrastructure.Shared.Dto;
using RedisCache.RedisRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedisCache.Token;

public class TokenRedisRepository: TypeBaseRepository<TokenDto>, ITokenRedisRepository
{
    public TokenRedisRepository(IRedisContext redis) : base(redis)
    {
    }
}

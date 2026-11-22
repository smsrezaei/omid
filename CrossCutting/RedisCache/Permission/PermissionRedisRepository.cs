using Infrastructure.Common.RedisCache.Context;
using Infrastructure.Shared.Dto.Permission;
using RedisCache.RedisRepository;

namespace RedisCache.Permission;

public class PermissionRedisRepository : TypeBaseRepository<PermissionDto>, IPermissionRedisRepository
{
    public PermissionRedisRepository(IRedisContext redis) : base(redis)
    {
    }
}

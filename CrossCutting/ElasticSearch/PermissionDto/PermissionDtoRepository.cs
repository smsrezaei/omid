using Infrastructure.Common.ElasticSearch.Contract;
using Nest;

namespace ElasticSearch.PermissionDto;

public class PermissionDtoDocumentRepository : RepositoryBase<Infrastructure.Shared.Dto.Permission.PermissionDtoDocument>, IPermissionDtoDocumentRepository
{
    public PermissionDtoDocumentRepository(IElasticClient client) : base(client)
    {
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common.ElasticSearch.Contract;

public interface IPermissionDtoDocumentRepository : IRepositoryBase<Infrastructure.Shared.Dto.Permission.PermissionDtoDocument>
{
}

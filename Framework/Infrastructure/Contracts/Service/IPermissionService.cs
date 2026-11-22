using Infrastructure.Shared.Dto.Permission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service
{
    public interface IPermissionService
    {
        public Task<List<PermissionDto>> Get();
    }
}

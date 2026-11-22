using Infrastructure.Shared.Dto.Person;
using Infrastructure.Shared.Dto.UserRole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface IUserRoleService
{
    public Task<Tuple<List<UserRoleDto>, long>> Get(int pageNo, int pageCount);
    public Task<UserRoleDto> GetById(long id);
    public Task<UserRoleDto> Create(UserRoleDto model);
    public Task<UserRoleDto> Update(UserRoleDto model);
    public Task<UserRoleDto> Delete(UserRoleDto model);
}

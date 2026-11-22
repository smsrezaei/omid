using Infrastructure.Shared.Dto.Common;
using Infrastructure.Shared.Dto.ECommerce;

namespace Infrastructure.Contracts.Service
{
    public interface IECommerceService
    {
        public Task<List<ECommerceUserDto>> Get();
        public Task<ECommerceUserDto> GetById(long id);
        public Task<ECommerceUserDto> GetUserProfileById(long id);
        public Task<ECommerceUserDto> GetByGuid(string guid);
        public Task<List<RoleDto>> GetUserRoles(ECommerceUserDto user);
        public Task<ECommerceUserDto> Create(ECommerceUserDto model);
        public Task AssignRoleToUser(ECommerceUserDto user, List<RoleDto> roleList);
        public Task<Tuple<List<ECommerceUserDto>, long>> UserFilter(ECommerceUserFilterDto model, int pageNo, int pageCount);
        public Task<Tuple<List<ECommerceUserDto>, long>> ECommerceSearch(ECommerceUserFilterRequestDto model, int pageNo, int pageCount);
        public Task<string> ECommerceSearchCSV(ECommerceUserFilterRequestDto model, int pageNo, int pageCount);
        public Task<ECommerceUserDto> CreateUserProfile(ECommerceUserDto model);
        public Task<ECommerceUserDto> UpdateUserProfile(ECommerceUserDto model);
        public Task<ECommerceUserDto> DeleteUserProfile(ECommerceUserDto model);

    }
}

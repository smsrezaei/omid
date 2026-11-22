using Infrastructure.Shared;
using Infrastructure.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.User;

public interface IUserService
{
    public Task<CustomActionResult<UserRegistrationDto>> GetUser(UserAuthenticationDto model);
    public Task<UserRegistrationDto> GetUserByUsername(string username);
    public Task<CustomActionResult> RegisterUser(UserRegistrationDto model);
    public Task<List<UserRegistrationDto>> Get(int pageNo, int pageCount);
    public Task<UserRegistrationDto> GetById(string id);
    public Task<UserRegistrationDto> Create(UserRegistrationDto model);
    public Task<UserRegistrationDto> Update(UserRegistrationDto model);
    public Task<UserRegistrationDto> Delete(UserRegistrationDto model);
    public Task AssignRoleToUser(long userId, long roleId);
    public Task UnAssignRoleToUser(long userId, long roleId);
    public Task AdminChangePassword(UserRegistrationDto model);
    public Task ChangePasswordOTP(UserAuthenticationOTPDto model);
    public Task SetLastLogin(long userId);
}

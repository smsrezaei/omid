using Infrastructure.Shared.Dto;
using Infrastructure.Shared.Dto.Permission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface ITokenService
{
    public Task<TokenDto> Set(TokenDto model);
    public Task<TokenDto> Get(string refreshToken);
}

using Infrastructure.Contracts.Service;
using Infrastructure.Shared.Dto;
using RedisCache.RedisRepository;

namespace Service.Token;

public class TokenService : ITokenService
{
    private readonly ITokenRedisRepository _tokenRedisRepository;

    public TokenService(ITokenRedisRepository tokenRedisRepository)
    {
        _tokenRedisRepository = tokenRedisRepository;
    }

    public async Task<TokenDto> Set(TokenDto model)
    {
        var data = _tokenRedisRepository.GetById(model.Id);
        if (data != null)
        {
            _tokenRedisRepository.Remove(data);
        }
        _tokenRedisRepository.Save(model, DateTime.Now.AddMonths(1).TimeOfDay);

        return data;
    }


    public async Task<TokenDto> Get(string refreshToken)
    {
        return _tokenRedisRepository.GetById(refreshToken);
    }
}

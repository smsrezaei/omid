using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Cart;
using Infrastructure.Shared.Dto.FactorDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Service;

public interface ICartService
{
    public Task<FactorResponseDto> AddProductToCart(CartRequestDto cartRequest, CurrentUser currentUser);
    public Task<FactorResponseDto> RemoveProductFromCart(CartRequestDto cartRequest, CurrentUser currentUser);
    public Task<FactorResponseDto> GetCartStatus(CurrentUser currentUser);
    public Task<FactorResponseDto> ClearCart(CurrentUser currentUser);
    public Task<bool> ConfirmCart(CurrentUser currentUser);
}

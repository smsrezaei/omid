using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Cart;
using Infrastructure.Shared.Dto.FactorDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Presentation.Filters;
using Presentation.Middleware.RateLimiting;
using System.Net;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[LimitRequests(MaxRequests = 10, TimeWindow = 1)]
[SecurityActionFilter]
public class CartController : BaseController
{
    private readonly ICartService _cartService;
    private readonly ILoggerManager _loggerManager;
    private readonly ILogger<CartController> _logger;
    public CartController(ICartService cartService, ILoggerManager loggerManager, ILogger<CartController> logger)
    {
        _cartService = cartService;
        _loggerManager = loggerManager;
        _logger = logger;
    }
    [HttpPost]
    [Route(nameof(AddProductToCart))]
    [ProducesResponseType(typeof(CustomActionResult<FactorResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddProductToCart([FromBody] CartRequestDto cartRequest)
    {
        var result = new CustomActionResult<FactorResponseDto>();
        try
        {
            result.Data = await _cartService.AddProductToCart(cartRequest, this.CurrentUser);
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpPost]
    [Route(nameof(RemoveProductFromCart))]
    [ProducesResponseType(typeof(CustomActionResult<FactorResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoveProductFromCart([FromBody] CartRequestDto cartRequest)
    {
        var result = new CustomActionResult<FactorResponseDto>();
        try
        {
            result.Data = await _cartService.RemoveProductFromCart(cartRequest, this.CurrentUser);
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpPost]
    [Route(nameof(GetCartStatus))]
    [ProducesResponseType(typeof(CustomActionResult<FactorResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCartStatus()
    {
        var result = new CustomActionResult<FactorResponseDto>();
        try
        {
            result.Data = await _cartService.GetCartStatus(this.CurrentUser);
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpPost]
    [Route(nameof(ClearCart))]
    [ProducesResponseType(typeof(CustomActionResult<FactorResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClearCart()
    {
        var result = new CustomActionResult<FactorResponseDto>();
        try
        {
            result.Data = await _cartService.ClearCart(this.CurrentUser);
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpPost]
    [Route(nameof(ConfirmCart))]
    [ProducesResponseType(typeof(CustomActionResult<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmCart()
    {
        var result = new CustomActionResult<bool>();
        try
        {
            result.Data = await _cartService.ConfirmCart(this.CurrentUser);
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
}

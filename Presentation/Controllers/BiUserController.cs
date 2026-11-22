using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.ECommerce;
using Microsoft.AspNetCore.Mvc;
using Presentation.Filters;
using System.Net;
using System.Text;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ECommerceController : BaseController
{
    private readonly IECommerceService _ECommerceService;
    private readonly ILoggerManager _loggerManager;
    private readonly ILogger<UserController> _logger;

    public ECommerceController(IECommerceService ECommerceService, ILoggerManager loggerManager, ILogger<UserController> logger)
    {
        _ECommerceService = ECommerceService; _loggerManager = loggerManager; _logger = logger;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CustomActionResult<ECommerceUserDto>), StatusCodes.Status200OK)]
    [SecurityActionFilter]
    public async Task<IActionResult> Get(long id)
    {
        var result = new CustomActionResult<ECommerceUserDto>();
        try
        {
            result.Data = await _ECommerceService.GetUserProfileById(id);
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpPost]
    [ProducesResponseType(typeof(CustomActionResult<List<ECommerceUserDto>>), StatusCodes.Status200OK)]
    [Route(nameof(UserFilter))]
    [SecurityActionFilter]
    public async Task<IActionResult> UserFilter(ECommerceUserFilterDto model, int pageNo, int pageCount)
    {
        var result = new CustomActionResult<List<ECommerceUserDto>>();
        try
        {
            var serviceResult = await _ECommerceService.UserFilter(model, pageNo, pageCount);
            result.Data = serviceResult.Item1;
            result.Total = serviceResult.Item2;
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpPost]
    [ProducesResponseType(typeof(CustomActionResult<List<ECommerceUserDto>>), StatusCodes.Status200OK)]
    [Route(nameof(ECommerceSearch))]
    public async Task<IActionResult> ECommerceSearch(ECommerceUserFilterRequestDto model, int pageNo, int pageCount)
    {
        var result = new CustomActionResult<List<ECommerceUserDto>>();
        try
        {
            var serviceResult = await _ECommerceService.ECommerceSearch(model, pageNo, pageCount);
            result.Data = serviceResult.Item1;
            result.Total = serviceResult.Item2;
            if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpPost]
    [ProducesResponseType(typeof(CustomActionResult<List<ECommerceUserDto>>), StatusCodes.Status200OK)]
    [Route(nameof(ECommerceSearchCSV))]
    public async Task<IActionResult> ECommerceSearchCSV(ECommerceUserFilterRequestDto model, int pageNo, int pageCount)
    {
        var result = new CustomActionResult<List<ECommerceUserDto>>();
        try
        {
            var serviceResult = await _ECommerceService.ECommerceSearchCSV(model, pageNo, pageCount);
            byte[] csvBytes = Encoding.UTF8.GetBytes(serviceResult);

            return File(csvBytes, "text/csv", "ECommerceSearch.csv");
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [SecurityActionFilter]
    [HttpPost]
    [ProducesResponseType(typeof(CustomActionResult<ECommerceUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Post([FromBody] ECommerceUserDto model)
    {
        var result = new CustomActionResult<ECommerceUserDto>();
        try
        {
            result.Data = await _ECommerceService.CreateUserProfile(model);
            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc += Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
            if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [SecurityActionFilter]
    [HttpPut]
    [ProducesResponseType(typeof(CustomActionResult<ECommerceUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Put([FromBody] ECommerceUserDto model)
    {
        var result = new CustomActionResult<ECommerceUserDto>();
        try
        {
            result.Data = await _ECommerceService.UpdateUserProfile(model);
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
    [SecurityActionFilter]
    [HttpDelete]
    [ProducesResponseType(typeof(CustomActionResult<ECommerceUserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromBody] ECommerceUserDto model)
    {
        var result = new CustomActionResult<ECommerceUserDto>();
        try
        {
            result.Data = await _ECommerceService.DeleteUserProfile(model);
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

using Infrastructure.Contracts.Service;
using Infrastructure.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Shared.Dto.UserRole;
using Infrastructure.Shared.Dto.UserRole.Validator;

using Infrastructure.Shared;
using Service.UserRole;
using Presentation.Filters;
using FluentValidation;
using System.Net;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[SecurityActionFilter]
public class UserRoleController : BaseController
{
    private readonly IUserRoleService _UserRoleService;
    private readonly ILoggerManager _loggerManager;
    private readonly ILogger<UserRoleController> _logger;
    public UserRoleController(IUserRoleService userRoleService, ILoggerManager loggerManager, ILogger<UserRoleController> logger)
    {
        _UserRoleService = userRoleService;
        _loggerManager = loggerManager;
        _logger = logger;
    }
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<UserRoleDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(int pageNo, int pageCount, CancellationToken ct)
    {
        var result = new CustomActionResult<List<UserRoleDto>>();
        try
        {
            var serviceResult = await _UserRoleService.Get(pageNo, pageCount);
            result.Data = serviceResult.Item1;
            result.Total = serviceResult.Item2;
            result.IsSuccess = true;
        }
        catch (Exception ex)
        {
            result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
            result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
            result.IsSuccess = false;
            _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
        }
        return Ok(result);
    }
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CustomActionResult<UserRoleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(int id)
    {
        var result = new CustomActionResult<UserRoleDto>();
        try
        {
            result.Data = await _UserRoleService.GetById(id);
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
    [ProducesResponseType(typeof(CustomActionResult<UserRoleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Post([FromBody] UserRoleDto model)
    {
        var result = new CustomActionResult<UserRoleDto>();
        try
        {
            new UserRoleValidator().ValidateAndThrow(model);
            result.Data = await _UserRoleService.Create(model);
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
    [HttpPut]
    [ProducesResponseType(typeof(CustomActionResult<UserRoleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Put([FromBody] UserRoleDto model)
    {
        var result = new CustomActionResult<UserRoleDto>();
        try
        {
            new UserRoleValidator().ValidateAndThrow(model);
            result.Data = await _UserRoleService.Update(model);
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
    [HttpDelete]
    [ProducesResponseType(typeof(CustomActionResult<UserRoleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromBody] UserRoleDto model)
    {
        var result = new CustomActionResult<UserRoleDto>();
        try
        {
            result.Data = await _UserRoleService.Delete(model);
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

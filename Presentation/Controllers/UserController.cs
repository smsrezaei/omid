using FluentValidation;
using Infrastructure.Contracts;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto;
using Infrastructure.Shared.Dto.Person;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Presentation.Filters;
using Service.User;
using System.Net;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]

public class UserController : BaseController
{
    private readonly IUserService _userService;
    private readonly ILoggerManager _loggerManager;
    private readonly ILogger<UserController> _logger;
    public UserController(IUserService  userService, ILoggerManager loggerManager, ILogger<UserController> logger)
    {
        _userService = userService; _loggerManager = loggerManager; _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<UserRegistrationDto>>), StatusCodes.Status200OK)]
    [SecurityActionFilter]
    public async Task<IActionResult> Get(int pageNo, int pageCount, CancellationToken ct)
    {
        var result = new CustomActionResult<List<UserRegistrationDto>>();
        try
        {
            result.Data = await _userService.Get(pageNo, pageCount);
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
    [ProducesResponseType(typeof(CustomActionResult<UserRegistrationDto>), StatusCodes.Status200OK)]
    [SecurityActionFilter]
    public async Task<IActionResult> Get(string id)
    {
        var result = new CustomActionResult<UserRegistrationDto>();
        try
        {
            result.Data = await _userService.GetById(id);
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
    [ProducesResponseType(typeof(CustomActionResult<UserRegistrationDto>), StatusCodes.Status200OK)]
    [SecurityActionFilter]
    public async Task<IActionResult> Post([FromBody] UserRegistrationDto model)
    {
        var result = new CustomActionResult<UserRegistrationDto>();
        try
        {
            new UserRegistrationValidator().ValidateAndThrow(model);
            result.Data = await _userService.Create(model);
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
    [ProducesResponseType(typeof(CustomActionResult<UserRegistrationDto>), StatusCodes.Status200OK)]
    [SecurityActionFilter]
    public async Task<IActionResult> Put([FromBody] UserRegistrationDto model)
    {
        var result = new CustomActionResult<UserRegistrationDto>();
        try
        {
            new UserRegistrationValidator().ValidateAndThrow(model);
            result.Data = await _userService.Update(model);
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

    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult), StatusCodes.Status200OK)]
    [Route(nameof(AssignRoleToUser))]
    [SecurityActionFilter]
    public async Task<IActionResult> AssignRoleToUser(long userId, long roleId) {
        var result = new CustomActionResult();
        try
        {
            await _userService.AssignRoleToUser(userId, roleId);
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
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult), StatusCodes.Status200OK)]
    [Route(nameof(UnAssignRoleToUser))]
    [SecurityActionFilter]
    public async Task<IActionResult> UnAssignRoleToUser(long userId, long roleId)
    {
        var result = new CustomActionResult();
        try
        {
            await _userService.UnAssignRoleToUser(userId, roleId);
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

    [HttpPost]
    [Route("AdminChangePassword")]
    [ProducesResponseType(typeof(CustomActionResult), StatusCodes.Status200OK)]
    [SecurityActionFilter]
    public async Task<IActionResult> AdminChangePassword([FromBody] UserRegistrationDto model)
    {
        var result = new CustomActionResult();
        try
        {
            new UserRegistrationValidator().ValidateAndThrow(model);
            await _userService.AdminChangePassword(model);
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

    [HttpPost]
    [Route("ChangePasswordOTP")]
    [ProducesResponseType(typeof(CustomActionResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePasswordOTP([FromBody]UserAuthenticationOTPDto model)
    {
        var result = new CustomActionResult();
        try
        {
            await _userService.ChangePasswordOTP(model);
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



    //[HttpDelete]
    //[ProducesResponseType(typeof(CustomActionResult<UserRegistrationDto>), StatusCodes.Status200OK)]
    //public async Task<IActionResult> Delete([FromBody] UserRegistrationDto model)
    //{
    //    var result = new CustomActionResult<UserRegistrationDto>();
    //    try
    //    {
    //        result.Data = await _userService.Delete(model);
    //        result.IsSuccess = true;
    //    }
    //    catch (Exception ex)
    //    {
    //        result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
    //        result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
    //        result.IsSuccess = false;
    //        _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
    //    }
    //    return Ok(result);
    //}
}

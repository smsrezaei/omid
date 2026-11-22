using Infrastructure.Contracts.Service;
using Infrastructure.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Shared.Dto.Message;
using Infrastructure.Shared.Dto.Message.Validator;

using Infrastructure.Shared;
using Service.Message;
using Presentation.Filters;
using AutoMapper;
using FluentValidation;
using System.Net;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MessageController : BaseController
{
    private readonly IMessageService _MessageService;
    private readonly ILoggerManager _loggerManager;
    private readonly ILogger<MessageController> _logger;
    private readonly IMapper _mapper;
    public MessageController(IMessageService messageService, ILoggerManager loggerManager, ILogger<MessageController> logger, IMapper mapper)
    {
        _MessageService = messageService;
        _loggerManager = loggerManager;
        _logger = logger;
        _mapper = mapper;
    }
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<MessageResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(int pageNo, int pageCount, CancellationToken ct)
    {
        var result = new CustomActionResult<List<MessageResponseDto>>();
        try
        {
            var serviceResult = await _MessageService.Get(pageNo, pageCount);
            result.Data = serviceResult.Item1;
            result.Total= serviceResult.Item2;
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
    [ProducesResponseType(typeof(CustomActionResult<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(int id)
    {
        var result = new CustomActionResult<MessageResponseDto>();
        try
        {
            result.Data = await _MessageService.GetById(id);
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
    [HttpGet]
    [Route(nameof(GetByMessageType))]
    [ProducesResponseType(typeof(CustomActionResult<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByMessageType(int id)
    {
        var result = new CustomActionResult<MessageResponseDto>();
        try
        {
            var serviceResult = await _MessageService.GetByMessageType(id);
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
    [ProducesResponseType(typeof(CustomActionResult<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Post([FromBody] MessageRequestDto model)
    {
        var result = new CustomActionResult<MessageResponseDto>();
        try
        {
            new MessageValidator().ValidateAndThrow(model);
            result.Data = await _MessageService.Create(model);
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
    [HttpPut]
    [ProducesResponseType(typeof(CustomActionResult<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Put([FromBody] MessageRequestDto model)
    {
        var result = new CustomActionResult<MessageResponseDto>();
        try
        {
            new MessageValidator().ValidateAndThrow(model);
            var user = this.CurrentUser;
            result.Data = await _MessageService.Update(model);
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
    [ProducesResponseType(typeof(CustomActionResult<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromBody] MessageRequestDto model)
    {
        var result = new CustomActionResult<MessageResponseDto>();
        try
        {
            var user = this.CurrentUser;
            result.Data = await _MessageService.Delete(model);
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


    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(CustomActionResult<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(int id)
    {
        MessageRequestDto model;
        var result = new CustomActionResult<MessageResponseDto>();
        try
        {
            model = _mapper.Map<MessageRequestDto>(await _MessageService.GetById(id));
            result.Data = await _MessageService.Delete(model);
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
    [HttpPatch]
    [ProducesResponseType(typeof(CustomActionResult<MessageResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Patch([FromQuery] string propertyName, [FromQuery] string value, [FromQuery] long id)
    {
        var result = new CustomActionResult<MessageResponseDto>();
        try
        {
            var user = this.CurrentUser;
            await _MessageService.Patch(propertyName, value, id);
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

using Infrastructure.Shared.Dto;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Person;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Contracts;
using Service.User;
using Infrastructure.Contracts.Service;
using System.Collections.Generic;
using Presentation.Filters;
using System.ComponentModel.DataAnnotations;
using Infrastructure.Shared.Dto.Person.Validator;
using Microsoft.AspNetCore.Http;
using FluentValidation;
using System.Net;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class PersonController : BaseController
    {
        private readonly IPersonService _personService;
        private readonly ILoggerManager _loggerManager;
        private readonly ILogger<PersonController> _logger;
        public PersonController(IPersonService personService, ILoggerManager loggerManager, ILogger<PersonController> logger) { _personService = personService; _loggerManager = loggerManager; _logger = logger; }

        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<PersonResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(int pageNo, int pageCount, CancellationToken ct)
        {
            var result = new CustomActionResult<List<PersonResponseDto>>();
            try
            {
                var serviceResult = await _personService.Get(pageNo, pageCount);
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
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(int id)
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                result.Data = await _personService.GetById(id);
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
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        [Route(nameof(GetByUserId))]
        public async Task<IActionResult> GetByUserId(int id)
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                result.Data = await _personService.GetByUserId(id);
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
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        [Route(nameof(GetByPhoneNumber))]
        public async Task<IActionResult> GetByPhoneNumber(string PhoneNumber)
        {
            var result = new CustomActionResult<List<PersonResponseDto>>();
            try
            {
                result.Data = await _personService.GetByPhoneNumber(PhoneNumber);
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
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        [Route(nameof(GetByUser))]
        public async Task<IActionResult> GetByUser()
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                result.Data = await _personService.GetByUserId(this.CurrentUser.UserId);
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
        [Route(nameof(GetDeletedPerson))]
        [ProducesResponseType(typeof(CustomActionResult<List<PersonResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDeletedPerson(int pageNo, int pageCount, CancellationToken ct)
        {
            var result = new CustomActionResult<List<PersonResponseDto>>();
            try
            {
                var serviceResult = await _personService.GetDeletedPerson(pageNo, pageCount);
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

        [SecurityActionFilter]
        [HttpPost]
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Post([FromBody] PersonRequestDto model)
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                new PersonValidator().ValidateAndThrow(model); 
                model.CreatedUser = this.CurrentUser.UserId;
                result.Data = await _personService.Create(model);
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
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Put([FromBody] PersonRequestDto model)
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                new PersonValidator().ValidateAndThrow(model);

                model.UpdatedUser= this.CurrentUser.UserId;
                model.UpdatedDate= DateTime.Now;
                result.Data = await _personService.Update(model);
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
        [Route(nameof(UpdateRegistrationInfo))]
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateRegistrationInfo([FromBody] UpdateRegistrationInfoRequestDto model)
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                result.Data = await _personService.UpdateRegistrationInfo(model);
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
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete([FromBody] PersonRequestDto model)
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                model.DeletedUser = this.CurrentUser.UserId;
                model.DeletedDate = DateTime.Now;
                result.Data = await _personService.Update(model);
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
        [ProducesResponseType(typeof(CustomActionResult<PersonResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Patch([FromQuery] string propertyName, [FromQuery] string value, [FromQuery] long id)
        {
            var result = new CustomActionResult<PersonResponseDto>();
            try
            {
                await _personService.Patch(propertyName, value, id);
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
}
//FluentValidation.Results.ValidationResult vresult = //if (!vresult.IsValid) result.ResponseDesc += vresult.ToString("~"); //Validate

//https://stackoverflow.com/questions/57616925/what-the-difference-between-fromform-and-frombody-in-asp-net-core
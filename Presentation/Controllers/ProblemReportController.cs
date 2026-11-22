using Infrastructure.Contracts.Service;
using Infrastructure.Contracts;
using Microsoft.AspNetCore.Mvc;
using Presentation.Filters;
using Infrastructure.Shared.Dto.ProblemReport;
using Infrastructure.Shared;
using System.Net;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProblemReportController : BaseController
    {
        private readonly IProblemReportService _ProblemReportService;
        private readonly ILoggerManager _loggerManager;
        private readonly ILogger<ProblemReportController> _logger;

        public ProblemReportController(IProblemReportService problemReportService, ILoggerManager loggerManager, ILogger<ProblemReportController> logger)
        {
            _ProblemReportService = problemReportService;
            _loggerManager = loggerManager;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<ProblemReportResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(int pageNo, int pageCount, CancellationToken ct)
        {
            var result = new CustomActionResult<List<ProblemReportResponseDto>>();
            try
            {
                var serviceResult = await _ProblemReportService.Get(pageNo, pageCount);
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
        [ProducesResponseType(typeof(CustomActionResult<ProblemReportResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(int id)
        {
            var result = new CustomActionResult<ProblemReportResponseDto>();
            try
            {
                result.Data = await _ProblemReportService.GetById(id);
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
        [SecurityActionFilter]
        [HttpPost]
        [ProducesResponseType(typeof(CustomActionResult<ProblemReportResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Post([FromBody] ProblemReportRequestDto model)
        {
            var result = new CustomActionResult<ProblemReportResponseDto>();
            try
            {
                model.CreatedUser = this.CurrentUser.UserId;
                result.Data = await _ProblemReportService.Create(model);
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
        [ProducesResponseType(typeof(CustomActionResult<ProblemReportResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Put([FromBody] ProblemReportRequestDto model)
        {
            var result = new CustomActionResult<ProblemReportResponseDto>();
            try
            {
                result.Data = await _ProblemReportService.Update(model);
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
        [ProducesResponseType(typeof(CustomActionResult<ProblemReportResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Patch([FromQuery] string propertyName, [FromQuery] string value, [FromQuery] long id)
        {
            var result = new CustomActionResult<ProblemReportResponseDto>();
            try
            {
                await _ProblemReportService.Patch(propertyName, value, id);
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
        [ProducesResponseType(typeof(CustomActionResult<ProblemReportResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete([FromBody] ProblemReportRequestDto model)
        {
            var result = new CustomActionResult<ProblemReportResponseDto>();
            try
            {
                result.Data = await _ProblemReportService.Update(model);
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

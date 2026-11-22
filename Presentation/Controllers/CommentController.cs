using FluentValidation;
using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Comment;
using Infrastructure.Shared.Dto.Comment.Validator;
using Microsoft.AspNetCore.Mvc;
using Presentation.Filters;
using System.Net;
using System.Text;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CommentController : BaseController
    {
        private readonly ICommentService _CommentService;
        private readonly ILoggerManager _loggerManager;
        private readonly ILogger<CommentController> _logger;
        public CommentController(ICommentService commentService, ILoggerManager loggerManager, ILogger<CommentController> logger)
        {
            _CommentService = commentService;
            _loggerManager = loggerManager;
            _logger = logger;
        }
        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<CommentResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(int pageNo, int pageCount, CancellationToken ct)
        {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.Get(pageNo, pageCount);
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
        [ProducesResponseType(typeof(CustomActionResult<CommentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(int id)
        {
            var result = new CustomActionResult<CommentResponseDto>();
            try
            {
                result.Data = await _CommentService.GetById(id);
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
        [ProducesResponseType(typeof(CustomActionResult<List<CommentResponseDto>>), StatusCodes.Status200OK)]
        [Route(nameof(GetByCommentTypeId))]
        public async Task<IActionResult> GetByCommentTypeId(int id)
        {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.GetByCommentTypeId(id);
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
        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<CommentResponseDto>>), StatusCodes.Status200OK)]
        [Route(nameof(GetByCommentTypeAndEntityIdWithPersonPaginated))]
        public async Task<IActionResult> GetByCommentTypeAndEntityIdWithPersonPaginated(long typeId, long entityId, int pageNo, int pageCount) {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.GetByCommentTypeAndEntityIdWithPersonPaginated(typeId, entityId , pageNo, pageCount );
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
        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<CommentResponseDto>>), StatusCodes.Status200OK)]
        [Route(nameof(GetAllByCommentTypeAndEntityIdWithPersonPaginated))]
        public async Task<IActionResult> GetAllByCommentTypeAndEntityIdWithPersonPaginated(long typeId, long entityId, int pageNo, int pageCount)
        {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.GetAllByCommentTypeAndEntityIdWithPersonPaginated(typeId, entityId, pageNo, pageCount);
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
        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<CommentResponseDto>>), StatusCodes.Status200OK)]
        [Route(nameof(GetAllWithPersonPaginated))]
        public async Task<IActionResult> GetAllWithPersonPaginated(int pageNo, int pageCount)
        {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.GetAllWithPersonPaginated(pageNo, pageCount);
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

        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<CommentResponseDto>>), StatusCodes.Status200OK)]
        [Route(nameof(GetByParentId))]
        public async Task<IActionResult> GetByParentId(long parentId, int pageNo, int pageCount, CancellationToken ct) {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.GetByParentId(parentId, pageNo, pageCount);
                result.Data = serviceResult.Item1;
                if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;
                result.Total = serviceResult.Item2;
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
        [ProducesResponseType(typeof(CustomActionResult<List<CommentResponseDto>>), StatusCodes.Status200OK)]
        [Route(nameof(GetByCommentTypeAndEntityIdWithChild))]
        public async Task<IActionResult> GetByCommentTypeAndEntityIdWithChild(long typeId, long entityId, int pageNo, int pageCount, int childCount, CancellationToken ct)
        {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.GetByCommentTypeAndEntityIdWithChild(typeId, entityId, pageNo, pageCount, childCount);
                result.Data = serviceResult.Item1;
                if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;
                result.Total = serviceResult.Item2;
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
        [ProducesResponseType(typeof(CustomActionResult<CommentResponseDto>), StatusCodes.Status200OK)]
        [Route(nameof(GetCommentByEntityTypeAndEntityIdAndUserId))]
        public async Task<IActionResult> GetCommentByEntityTypeAndEntityIdAndUserId(long typeId, long entityId, long userId, CancellationToken ct)
        {
            var result = new CustomActionResult<CommentResponseDto>();
            try
            {
                result.Data = await _CommentService.GetCommentByEntityTypeAndEntityIdAndUserId(typeId, entityId, userId);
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
        [ProducesResponseType(typeof(CustomActionResult<List<CommentFilterRequestDto>>), StatusCodes.Status200OK)]
        [Route(nameof(CommentSearch))]
        public async Task<IActionResult> CommentSearch(CommentFilterRequestDto model, int pageNo, int pageCount)
        {
            var result = new CustomActionResult<List<CommentResponseDto>>();
            try
            {
                var serviceResult = await _CommentService.CommentSearch(model, pageNo, pageCount);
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
        [ProducesResponseType(typeof(CustomActionResult<List<CommentFilterRequestDto>>), StatusCodes.Status200OK)]
        [Route(nameof(CommentSearchCSV))]
        public async Task<IActionResult> CommentSearchCSV(CommentFilterRequestDto model, int pageNo, int pageCount)
        {
            var result = new CustomActionResult<List<CommentFilterRequestDto>>();
            try
            {
                var serviceResult = await _CommentService.CommentSearchCSV(model, pageNo, pageCount);
                byte[] csvBytes = Encoding.UTF8.GetBytes(serviceResult);

                return File(csvBytes, "text/csv", "CommentSearch.csv");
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
        [ProducesResponseType(typeof(CustomActionResult<CommentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Post([FromBody] CommentRequestDto model)
        {
            var result = new CustomActionResult<CommentResponseDto>();
            try
            {
                new CommentValidator().ValidateAndThrow(model);
                model.CreatedUser = this.CurrentUser.UserId;
                result.Data = await _CommentService.Create(model);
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
        [ProducesResponseType(typeof(CustomActionResult<CommentResponseDto>), StatusCodes.Status200OK)]
        [SecurityActionFilter]
        public async Task<IActionResult> Put([FromBody] CommentRequestDto model)
        {
            var result = new CustomActionResult<CommentResponseDto>();
            try
            {
                new CommentValidator().ValidateAndThrow(model);
                result.Data = await _CommentService.Update(model);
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
        [ProducesResponseType(typeof(CustomActionResult<CommentResponseDto>), StatusCodes.Status200OK)]
        [SecurityActionFilter]
        public async Task<IActionResult> Delete([FromBody] CommentRequestDto model)
        {
            var result = new CustomActionResult<CommentResponseDto>();
            try
            {
                result.Data = await _CommentService.Delete(model);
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

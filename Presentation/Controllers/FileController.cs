using IdentityModel.OidcClient;
using Infrastructure.Contracts.Service;
using Infrastructure.Contracts;
using Infrastructure.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Common;
using Infrastructure.Shared.Dto.Common;
using Microsoft.AspNetCore.Authorization;
using AutoMapper.Internal;
using Presentation.Middleware.RateLimiting;
using Presentation.Filters;
using System.Net;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : BaseController
    {
        private readonly IFileService _fileService;
        private readonly ILoggerManager _loggerManager;
        private readonly ILogger<FileController> _logger;
        public FileController(IFileService fileService, ILoggerManager loggerManager, ILogger<FileController> logger)
        { _fileService = fileService; _loggerManager = loggerManager; _logger = logger; }

        [HttpGet]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [Route(nameof(GetFile))]
        [AllowAnonymous]
        public async Task<FileStreamResult> GetFile(string fileName, long fileId)
        {
            string mimeType = "application/octet-stream";
            Stream stream = new MemoryStream(await _fileService.GetFile(fileId));

            return new FileStreamResult(stream, mimeType)
            {
                FileDownloadName = fileName
            };
        }
        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<FileArchiveModel>), StatusCodes.Status200OK)]
        [Route(nameof(GetFileById))]
        [AllowAnonymous]
        public async Task<IActionResult> GetFileById(long fileId)
        {
            CustomActionResult<FileArchiveModel> result = new CustomActionResult<FileArchiveModel>();
            try
            {
                var data = await _fileService.GetFileById(fileId);
                if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

                result.Data = data;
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
        [ProducesResponseType(typeof(CustomActionResult<FileArchiveModel>), StatusCodes.Status200OK)]
        [Route(nameof(GetFileByIdWithContent))]
        [AllowAnonymous]
        public async Task<IActionResult> GetFileByIdWithContent(long fileId)
        {
            CustomActionResult<FileArchiveModel> result = new CustomActionResult<FileArchiveModel>();
            try
            {
                var data = await _fileService.GetFileByIdWithContent(fileId);
                if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;

                result.Data = data;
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
        [ProducesResponseType(typeof(CustomActionResult<List<FileArchiveModel>>), StatusCodes.Status200OK)]
        [Route(nameof(GetFileByEntityTypeEntityId))]
        [AllowAnonymous]
        public async Task<IActionResult> GetFileByEntityTypeEntityId(long entityTypeId, long entityId, long userId)
        {
            CustomActionResult<List<FileArchiveModel>> result = new CustomActionResult<List<FileArchiveModel>>();
            try
            {
                result.Data = await _fileService.GetFileByEntityTypeEntityId(entityTypeId, entityId, userId);
                if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;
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
        [ProducesResponseType(typeof(CustomActionResult<List<FileArchiveModel>>), StatusCodes.Status200OK)]
        [Route(nameof(GetFileByEntityTypeId))]
        [AllowAnonymous]
        public async Task<IActionResult> GetFileByEntityTypeId(long entityTypeId, int pageNo, int pageCount)
        {
            var result = new CustomActionResult<List<FileArchiveModel>>();
            try
            {
                var serviceResult = await _fileService.GetFileByEntityTypeId(entityTypeId, pageNo, pageCount);
                result.Data = serviceResult.Item1;
                result.Total = serviceResult.Item2;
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


        /// <summary>
        /// filename , file url is reqired 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [SecurityActionFilter]
        [HttpPost]
        [ProducesResponseType(typeof(CustomActionResult<FileArchiveModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Post([FromBody] FileArchiveModel model)
        {
            var result = new CustomActionResult<FileArchiveModel>();
            try
            {
                model.CreatedUser = this.CurrentUser.UserId;
                model.CreatedDate = DateTime.Now;
                result.Data = await _fileService.Create(model);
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
        [HttpPost]
        [ProducesResponseType(typeof(CustomActionResult<List<FileArchiveModel>>), StatusCodes.Status200OK)]
        [Route(nameof(UploadFile))]
        public async Task<IActionResult> UploadFile(List<IFormFile> file) {
            CustomActionResult<List<FileArchiveModel>> result = new CustomActionResult<List<FileArchiveModel>>();
            try { 
                List<FileArchiveModel> FilesToUpload = new List<FileArchiveModel>();
                foreach (IFormFile f in file)
                {
                    if (f.Length > 0 && f.Length <= 10485760) //10MB
                    {
                        FileArchiveModel FileToUpload = new FileArchiveModel
                        {
                            FileName = f.FileName,
                            FileType = f.ContentType,
                            FileExtension = Path.GetExtension(f.FileName),
                            FileSize = f.Length
                        };
                        FileToUpload.CreatedUser = this.CurrentUser.UserId; 
                        using (MemoryStream ms = new MemoryStream())
                        {
                            f.CopyTo(ms);
                            FileToUpload.FileContent = Convert.ToBase64String(ms.ToArray());
                        }
                        FilesToUpload.Add(FileToUpload);
                    }
                }
                var data  = await _fileService.UploadFiles(FilesToUpload);
                foreach (var item in data) {
                    item.FileContent = "";
                }
                result.Data= data;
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
        [HttpPut]
        [ProducesResponseType(typeof(CustomActionResult<FileArchiveModel>), StatusCodes.Status200OK)]
        [Route(nameof(UpdateFileEntityTypeEntityId))]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateFileEntityTypeEntityId(FileEntityTypeEntityId file)
        {
            CustomActionResult<FileArchiveModel> result = new CustomActionResult<FileArchiveModel>();
            try
            {
                result.Data = await _fileService.UpdateFileEntityTypeEntityId(file);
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

    }
}

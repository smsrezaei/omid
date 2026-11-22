using Infrastructure.Contracts.Service;
using Infrastructure.Contracts;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Contracts.DapperRepository;
using Infrastructure.Shared.Dto.Common;
using Infrastructure.Shared;
using Nest;
using Infrastructure.Shared.Dto.Search;
using Repository.ECommerce.DapperRepository.Search;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : BaseController
    {
        private readonly ISearchservice _searchService;
        private readonly ILoggerManager _loggerManager;
        private readonly ILogger<SearchController> _logger;

        public SearchController(ILoggerManager loggerManager, ILogger<SearchController> logger, ISearchservice searchService)
        {
            _loggerManager = loggerManager;
            _logger = logger;
            _searchService = searchService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(CustomActionResult<List<SearchResponseDto>>), StatusCodes.Status200OK)]
        [Route(nameof(GetSearchItems))]
        public async Task<IActionResult> GetSearchItems(string searchText)
        {
            var result = new CustomActionResult<List<SearchResponseDto>>();
            try
            {
                var serviceResult = await _searchService.GetSearchItems(searchText);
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
        /// <summary>
        /// sortOrder : VIEW NEWER LIKE OLDER , categoryCategoryId : IS OPTIONAL
        /// </summary>
        /// <param name="searchText"></param>
        /// <param name="categoryCategoryId">IS OPTIONAL</param>
        /// <param name="sortOrder">VIEW NEWER LIKE OLDER</param>
        /// <param name="pageNo"></param>
        /// <param name="pageCount"></param>
        /// <returns></returns>
        //[HttpGet]
        //[ProducesResponseType(typeof(CustomActionResult<List<SearchResponseDto>>), StatusCodes.Status200OK)]
        //[Route(nameof(GetLessonSearch))]
        //public async Task<IActionResult> GetLessonSearch(string searchText, long categoryCategoryId, string sortOrder, int pageNo, int pageCount)
        //{
        //    var result = new CustomActionResult<List<SearchResponseDto>>();
        //    try
        //    {
        //        var serviceResult = await _searchService.GetLessonSearch(searchText, categoryCategoryId, sortOrder, pageNo, pageCount);
        //        result.Data = serviceResult.Item1;
        //        result.Total = serviceResult.Item2;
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
}

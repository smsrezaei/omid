using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Common;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Pkcs;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
//[SecurityActionFilter]
[ResponseCache(Duration = 3600)]
public class CommonController : BaseController
{
    private readonly ICommonService _commonService;
    private readonly ILoggerManager _loggerManager;
    private readonly ILogger<PersonController> _logger;
    public CommonController(ICommonService commonService, ILoggerManager loggerManager, ILogger<PersonController> logger) 
    { _commonService = commonService; _loggerManager = loggerManager; _logger = logger; }

    [HttpGet] 
    [ProducesResponseType(typeof(CustomActionResult<List<RoleDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetRoles))]
    public async Task<IActionResult> GetRoles(CancellationToken ct)
    {
        var me = this.CurrentUser;
        var result = new CustomActionResult<List<RoleDto>>();
        var serviceResult = await _commonService.GetRole();
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet] 
    [ProducesResponseType(typeof(CustomActionResult<List<PersonTypeDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetPersonType))]
    public async Task<IActionResult> GetPersonType(CancellationToken ct)
    {
        var result = new CustomActionResult<List<PersonTypeDto>>(); 
        var serviceResult = await _commonService.GetPersonType();
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<MessageTypeDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetMessageType))]
    public async Task<IActionResult> GetMessageType(CancellationToken ct)
    {
        var result = new CustomActionResult<List<MessageTypeDto>>();
        var serviceResult = await _commonService.GetMessageType();
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet] 
    [ProducesResponseType(typeof(CustomActionResult<List<CommentTypeDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetCommentType))]
    public async Task<IActionResult> GetCommentType(CancellationToken ct)
    {
        var result = new CustomActionResult<List<CommentTypeDto>>(); 
        var serviceResult = await _commonService.GetCommentType();
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet] 
    [ProducesResponseType(typeof(CustomActionResult<List<StateDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetState))]
    public async Task<IActionResult> GetState(CancellationToken ct)
    {
        var result = new CustomActionResult<List<StateDto>>();
        var serviceResult = await _commonService.GetState();
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet] 
    [ProducesResponseType(typeof(CustomActionResult<List<CityDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetCityByStateId))]
    [ResponseCache(Duration = 1)]
    public async Task<IActionResult> GetCityByStateId([FromQuery] int stateId, CancellationToken ct)
    {
        var result = new CustomActionResult<List<CityDto>>(); 
        var serviceResult = await _commonService.GetCity(stateId);
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<CityDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetCityByCityId))]
    public async Task<IActionResult> GetCityByCityId([FromQuery] int cityId, CancellationToken ct)
    {
        var result = new CustomActionResult<CityDto>();
        result.Data = await _commonService.GetCityByCityId(cityId);
        return Ok(result);
    }
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<ProblemReportTypeDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetProblemReportType))]
    public async Task<IActionResult> GetProblemReportType()
    {
        var result = new CustomActionResult<List<ProblemReportTypeDto>>();
        var serviceResult = await _commonService.GetProblemReportType();
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<ReportTypeDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetReportTypeByProblemReportTypeId))]
    public async Task<IActionResult> GetReportTypeByProblemReportTypeId(long Id)
    {
        var result = new CustomActionResult<List<ReportTypeDto>>();
        var serviceResult = await _commonService.GetReportTypeByProblemReportTypeId(Id);
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
    [HttpGet]
    [ProducesResponseType(typeof(CustomActionResult<List<FileEntityTypeDto>>), StatusCodes.Status200OK)]
    [Route(nameof(GetFileEntityType))]
    public async Task<IActionResult> GetFileEntityType()
    {
        var result = new CustomActionResult<List<FileEntityTypeDto>>();
        var serviceResult = await _commonService.GetFileEntityType();
        result.Data = serviceResult.Item1;
        result.Total = serviceResult.Item2;
        return Ok(result);
    }
}


using Asp.Versioning;
using Infrastructure.Common.Utility;
using Infrastructure.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Presentation.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class BaseController : ControllerBase
{

    protected CurrentUser CurrentUser
    {
        get
        {
            var user = User.GetCurrentUser(this.HttpContext);
            user.JwtToken = Request.Headers.Authorization.ToString().Substring(6);
            return user;
        }
    }
}

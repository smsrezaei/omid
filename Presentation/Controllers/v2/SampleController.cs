using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers.v2
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("2.0")]
    public class SampleController : BaseController
    {
        public SampleController() { }
        [HttpGet]
        [Route("[action]")]
        public string Alive() => ".Net Core Web API Version 2";
    }
}

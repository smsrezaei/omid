using System.Net;
using System.Text;

namespace Presentation.Middleware;


public class RequestSizeMiddleware : IMiddleware
{
    private readonly ILogger<RequestSizeMiddleware> _logger;
    public RequestSizeMiddleware( ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory?.CreateLogger<RequestSizeMiddleware>() ?? throw new ArgumentNullException(nameof(loggerFactory));
    }
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if ( context.Request.Method == "GET" && !string.IsNullOrEmpty(context.Request.Query["pageCount"]) && long.Parse(context.Request.Query["pageCount"].ToString()) > 200 ) {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            return;
        }

        await next(context);
    }

}

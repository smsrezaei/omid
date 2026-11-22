using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Service.Permission;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Authorization
{
    public class PermissionsMiddleware : IMiddleware
    {
        private readonly ILogger<PermissionsMiddleware> _logger;
        private ClaimsIdentity _principal;
        private readonly IPermissionService _permissionService;
        public PermissionsMiddleware(ILogger<PermissionsMiddleware> logger, IPermissionService permissionService)
        {
            _logger = logger;
            _permissionService = permissionService;
        }


        public async Task InvokeAsync(HttpContext context, RequestDelegate _next)
        {
            if (context.User.Identity == null || !context.User.Identity.IsAuthenticated)
            {
                await _next(context);
                return;
            }

            var permissions  = await _permissionService.Get();

            var cancellationToken = context.RequestAborted;

            _principal = (context.User.Identity as ClaimsIdentity);
            CurrentUser cuser = new CurrentUser();

            cuser.UserId = long.Parse(_principal.Claims.FirstOrDefault(q => q.Type == ClaimTypes.Sid).Value);
            cuser.UserName = _principal.Claims.FirstOrDefault(q => q.Type == ClaimTypes.Name).Value;
            cuser.UserGuid = _principal.Claims.FirstOrDefault(q => q.Type == "Guid").Value;
            cuser.Roles = _principal.Claims.FirstOrDefault(q => q.Type == "Roles").Value;

            var route = "";
            foreach (var item in context.Request.RouteValues)
            {
                if (item.Key.ToLower() == "id") continue;
                route = item.Value + "/" + route;
            }

            //context.Response.Clear();
            //context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            //await context.Response.WriteAsync("Unauthorized");
            //return;

            await _next(context);
        }
    }
}
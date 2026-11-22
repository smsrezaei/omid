using API.Authorization;
using CrossCutting.LoggerService;
using IdentityModel;
using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Service.Permission;
using System.Diagnostics;
using System.Net;
using System.Security.Claims;

namespace Presentation.Filters;

public class SecurityActionFilter : ActionFilterAttribute
{
    private ILogger<SecurityActionFilter> _logger;
    private ILoggerManager _loggerManager;
    private ClaimsIdentity _principal;
    private IPermissionService _permissionService;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        try
        {
            var svc = context.HttpContext.RequestServices;
            _logger = (ILogger<SecurityActionFilter>)svc.GetService(typeof(ILogger<SecurityActionFilter>));
            _loggerManager = (ILoggerManager)svc.GetService<ILoggerManager>();
            _permissionService = (IPermissionService)svc.GetService(typeof(IPermissionService));

            if (context.HttpContext.User.Identity == null || !context.HttpContext.User.Identity.IsAuthenticated)
            {
                if (context.HttpContext.Request.Method.ToUpper() == "GET")
                {
                    base.OnActionExecuting(context);
                    return;
                }
            }

            _principal = (context.HttpContext.User.Identity as ClaimsIdentity);
            CurrentUser cuser = new CurrentUser();

            cuser.UserId = long.Parse(_principal.Claims.FirstOrDefault(q => q.Type == ClaimTypes.Sid).Value);
            cuser.UserName = _principal.Claims.FirstOrDefault(q => q.Type == ClaimTypes.Name).Value;
            cuser.UserGuid = _principal.Claims.FirstOrDefault(q => q.Type == "Guid").Value;
            cuser.Roles = _principal.Claims.FirstOrDefault(q => q.Type == "Roles").Value;

            //context.HttpContext.Response.Headers.Add(_name, _value);

            var route = "";
            foreach (var item in context.HttpContext.Request.RouteValues)
            {
                if (item.Key.ToLower() == "id") continue;
                route = item.Value + "/" + route;
            }

            var permissions = _permissionService.Get().Result;

            var userRoles = cuser.Roles.ToLower().Split(",").ToList();
            var controller = route.Split("/")[0].ToLower();
            var action = route.Split("/")[1].ToLower();
            bool isAuthorized = false;
            foreach (var role in userRoles)
            {
                if (permissions.Where(x => x.Controller.ToLower() == controller && x.Action.ToLower() == action && x.Roles.ToLower().Contains(role)).Any())
                {
                    isAuthorized = true;
                    break;
                }
            }

            if (!isAuthorized)
            {
                context.Result = new UnauthorizedResult();
                return;
            }
        }
        catch (Exception ex) { _logger.LogError(ex.Message); _loggerManager.LogError(ex.Message);  context.Result = new UnauthorizedResult(); return;  }
        base.OnActionExecuting(context);
    }
    public override void OnActionExecuted(ActionExecutedContext filterContext)
    {
        Log("OnActionExecuted", filterContext.RouteData);
    }

    public override void OnResultExecuting(ResultExecutingContext filterContext)
    {
        Log("OnResultExecuting", filterContext.RouteData);
    }

    public override void OnResultExecuted(ResultExecutedContext filterContext)
    {
        Log("OnResultExecuted", filterContext.RouteData);
    }
    private void Log(string methodName, RouteData routeData)
    {
        var controllerName = routeData.Values["controller"];
        var actionName = routeData.Values["action"];
        var message = String.Format("{0} controller:{1} action:{2}", methodName, controllerName, actionName);
        Debug.WriteLine(message, "Action Filter Log");
    }

}

// https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions-1/controllers-and-routing/understanding-action-filters-cs
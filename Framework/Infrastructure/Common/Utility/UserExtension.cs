using Infrastructure.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Common.Utility;

public static class UserExtension
{
    public static CurrentUser GetCurrentUser(this ClaimsPrincipal principal, HttpContext http)
    {
        try
        {
            CurrentUser cuser = new CurrentUser();
            cuser.UserId = long.Parse(principal.Claims.FirstOrDefault(q => q.Type == ClaimTypes.Sid).Value);
            cuser.UserName = principal.Claims.FirstOrDefault(q => q.Type == ClaimTypes.Name).Value;
            cuser.UserGuid = principal.Claims.FirstOrDefault(q => q.Type == "Guid").Value;
            cuser.Roles = principal.Claims.FirstOrDefault(q => q.Type == "Roles").Value;
            cuser.EwanoId = principal.Claims.FirstOrDefault(q => q.Type == "EwanoId")?.Value ?? "";

            return cuser;
        }catch(Exception ex)
        {
            http.Response.StatusCode = 401;
            http.Response.WriteAsync(ex.ToString());
            return null;
        }
    }
}
            //cuser.EwanoToken = principal.Claims.FirstOrDefault(q => q.Type == "EwanoToken")?.Value?? "";
            //cuser.EwanoRefreshToken = principal.Claims.FirstOrDefault(q => q.Type == "EwanoRefreshToken")?.Value?? "";
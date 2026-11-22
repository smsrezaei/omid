using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Common.Utility;

public static class JwtConfig
{
    public static void ConfigureJWT(this IServiceCollection services)
    {
        var authenticationProviderKey = "TinaToken.TinaToken.TinaToken.TinaToken";
        var signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("TinaToken.TinaToken.TinaToken.TinaToken"));
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateIssuer = true,
            ValidIssuer = "SecureApiUser",
            ValidateAudience = true,
            ValidAudience = "SecureApiUser",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RequireExpirationTime = true,
        };

        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme = authenticationProviderKey;
        }).AddJwtBearer(authenticationProviderKey, x =>
        {
            x.RequireHttpsMetadata = false;
            x.TokenValidationParameters = tokenValidationParameters;
            x.Events = new JwtBearerEvents()
            {
                OnMessageReceived = context =>
                {
                    var header = context.Request.Headers["Authorization"];
                    if (!(context.Request.Path.Value.ToLower().Contains("swagger")
                        || context.Request.Path.Value.ToLower().Contains("hub")
                        || context.Request.Path.Value.ToLower().Contains("payment")
                        || context.Request.Path.Value.ToLower().Contains("health")
                        || context.Request.Path.Value.ToLower().Contains("hangfire")
                        || context.Request.Path.Value.ToLower().Contains("account/register")
                        || (context.Request.Method.ToLower() == "get"
                                &&
                                !(context.Request.Path.Value.ToLower().Contains("bankaccount") ||
                                context.Request.Path.Value.ToLower().Contains("coupon") ||
                                context.Request.Path.Value.ToLower().Contains("document") ||
                                context.Request.Path.Value.ToLower().Contains("transaction") ||
                                context.Request.Path.Value.ToLower().Contains("accounting") ||
                                context.Request.Path.Value.ToLower().Contains("/user") ||
                                context.Request.Path.Value.ToLower().Contains("subscriptionplandiscount") ||
                                context.Request.Path.Value.ToLower().Contains("wallet"))
                                )
                        || (context.Request.Method.ToLower() == "post"
                                &&
                                (context.Request.Path.Value.ToLower().Contains("message") 
                                    || context.Request.Path.Value.ToLower().Contains("like") 
                                    || context.Request.Path.Value.ToLower().Contains("changepasswordotp")
                                    || context.Request.Path.Value.ToLower().Contains("comment")
                                )
                                )
                        //|| (context.Request.Method.ToLower() == "delete"
                        //        &&
                        //        ( context.Request.Path.Value.ToLower().Contains("factor")
                        //        )
                        //        )
                        || context.Request.Path.Value.ToLower().Contains("login")) && string.IsNullOrEmpty(header)
                        )
                    {
                        context.Response.StatusCode = 401;
                        context.Response.CompleteAsync();
                    }
                    return Task.CompletedTask;
                },
                OnAuthenticationFailed = context =>
                {
                    //if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                    //{
                    //    context.Response.Headers.Add("Token-Expired", "true");
                    //    context.Response.StatusCode = 401;
                    //    context.Response.CompleteAsync();
                    //}
                    return Task.CompletedTask;
                }
            };
        });
    }
}
// https://stackoverflow.com/questions/55150099/jwt-token-expiration-time-failing-net-core
// https://stackoverflow.com/questions/52379848/asp-net-core-jwt-authentication-allows-expired-tokens
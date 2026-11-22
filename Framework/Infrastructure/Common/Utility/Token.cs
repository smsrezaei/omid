using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Infrastructure.Common.Utility;

public static class Token
{
    public static async Task<string> GenerateToken(string userName, string userGuid, long userId , string roles, /*string ewanoToken="", string ewanoRefreshToken="",*/ string ewanoId = "")
    {
        SymmetricSecurityKey secrectKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("TinaToken.TinaToken.TinaToken.TinaToken"));
        SigningCredentials signingCredentials = new SigningCredentials(secrectKey, SecurityAlgorithms.HmacSha256);
        JwtSecurityToken tokenOptions = new JwtSecurityToken
        (
            issuer: "SecureApiUser",
            audience: "SecureApiUser",
            claims: new List<Claim>()
            {
                    new Claim( ClaimTypes.Name , userName),
                    new Claim( "Guid" , userGuid),
                    new Claim( ClaimTypes.Sid , userId.ToString() ),
                    new Claim( "Roles", roles ),
                    new Claim( "EwanoId", ewanoId ),
            },
            expires: DateTime.Now.AddHours(8),
            signingCredentials: signingCredentials
        );
        string token = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        return await Task.FromResult(token);
    }

}
                    //new Claim( "EwanoToken", ewanoToken ),
                    //new Claim( "EwanoRefreshToken", ewanoRefreshToken ),
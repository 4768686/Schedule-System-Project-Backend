using Interface;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Model.Dto.User;
using Model.Other;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    internal class CustomJWTService : ICustomJWTService
    {
        private readonly JWTTokenOptions _JWTTokenOptions;
        public CustomJWTService(IOptionsMonitor<JWTTokenOptions> options)
        {
            _JWTTokenOptions = options.CurrentValue;
        }
        public async Task<string> GetToken(UserRes user)
        {
            var result = await Task.Run(() =>
            {
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim("nickname", user.NickName),
                    new Claim(ClaimTypes.Role, user.UserType.ToString()),
                    // 添加更多标准Claim
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
                };

                SymmetricSecurityKey key = new SymmetricSecurityKey
                (Encoding.UTF8.GetBytes(_JWTTokenOptions.SecurityKey));

                SigningCredentials creds = new SigningCredentials(key,
                    SecurityAlgorithms.HmacSha256);

                JwtSecurityToken token = new JwtSecurityToken(
                    issuer: _JWTTokenOptions.Issuer,
                    audience: _JWTTokenOptions.Audience,
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(60),
                    notBefore: null,
                    signingCredentials: creds
                );

                string res = new JwtSecurityTokenHandler().WriteToken(token);
                return res;
            });
            return result;
        }
    }
}

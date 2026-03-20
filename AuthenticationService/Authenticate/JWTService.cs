using AuthenticationService.Models;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthenticationService.Authenticate
{
    public interface IJWTService
    {
        string GenerateAccessToken(string identity_id, string role);
        string GenerateRefreshToken(string identity_id, string role);
        (string identity_id, string role) ValidateToken(string refreshToken);
    }

    public class JWTService(IConfiguration configuration) : IJWTService
    {
        private readonly string jwtKey =
            configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT:Key is required in appsettings.json"
            );
        private readonly string issuer =
            configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "JWT:Issuer is required in appsettings.json"
            );
        private readonly string audience =
            configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "JWT:Audience is required in appsettings.json"
            );

        public string GenerateAccessToken(string identity_id, string role)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.UniqueName, identity_id),
                new Claim(ClaimTypes.Role, role),
                new Claim("token_type", "Access")
            };
            if(int.TryParse(configuration["JWT:accessTokenExpirationMinutes"], out int expireMinutes))
            {
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                );

                var creds = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            throw new Exception("JWT:accessTokenExpirationMinutes is required in appsettings.json");
        }

        public string GenerateRefreshToken(string identity_id, string role)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.UniqueName, identity_id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, role),
                new Claim("token_type", "refresh")
            };
            if (int.TryParse(configuration["JWT:refreshTokenExpirationDays"], out int expireDays))
            {
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                );

                var creds = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddSeconds(expireDays),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            throw new Exception("JWT:refreshTokenExpirationDays is required in appsettings.json");
        }

        public (string identity_id, string role) ValidateToken(string refreshToken)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey));
                var principal = tokenHandler.ValidateToken(refreshToken, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = key,

                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var tokenType = principal.FindFirst("token_type")?.Value.ToLower();
                var userId = principal.FindFirst(ClaimTypes.Name)?.Value.ToLower();
                var role = principal.FindFirst(ClaimTypes.Role)?.Value.ToUpper();
                if (
                    tokenType == "refresh" &&
                    !string.IsNullOrEmpty(userId) &&
                    !string.IsNullOrEmpty(role)
                )
                {
                    Console.WriteLine(userId, role);
                    return (userId, role);
                }
                throw new Exception("Invalid Refresh Token");
            } catch
            {
                return ("", "");
            }
        }
    }
}

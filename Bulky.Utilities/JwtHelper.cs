using Bulky.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bulky.Utilities
{
    public static class JwtHelper
    {
        // Corrected JwtHelper.cs with explicit null checks
        public static string GenerateJwtToken(ApplicationUser user, IList<string> roles, IConfiguration config)
        {
            var jwtKey = config["Jwt:Key"];
            var jwtIssuer = config["Jwt:Issuer"];
            var jwtAudience = config["Jwt:Audience"];
            var expireMinutesString = config["Jwt:ExpireMinutes"];

            if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(jwtIssuer) ||
                string.IsNullOrEmpty(jwtAudience) || string.IsNullOrEmpty(expireMinutesString))
            {
                throw new InvalidOperationException("One or more JWT configuration values are missing.");
            }

            if (!double.TryParse(expireMinutesString, out double expireMinutes))
                throw new InvalidOperationException("Jwt:ExpireMinutes is not a valid number.");

            
            //Console.WriteLine($"JWT Key: {jwtKey}, Issuer: {jwtIssuer}, Audience: {jwtAudience}, Expire: {expireMinutes}");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Email ?? ""),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Name, user.UserName ?? "")
    };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthModule.Dtos;
using Microsoft.IdentityModel.Tokens;

namespace AuthModule.Services;

public static class AuthenticationData
{
    public static async Task<AuthenticationDataDto> AuthenticationDataUser(UserForDetailedDto user, TokenData tokenData, string tenantId)
    {
        var token = GenerateJwtToken(user, tokenData, tenantId);
        return new AuthenticationDataDto { Token = token, User = user };
    }

    public static string GenerateJwtToken(UserForDetailedDto user, TokenData tokenData, string tenantId)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(tokenData.Key);
        
        var claims = new List<Claim> {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("tenantId", tenantId)
        };

        foreach (var menu in user.Menus)
        {
            claims.Add(new Claim(ClaimTypes.Role, menu.Name));
        }

        var tokenDescriptor = new SecurityTokenDescriptor {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = tokenData.Issuer,
            Audience = tokenData.Audience
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;

namespace AuthModule.Services;

public class TokenData
{
    public string Key { get; set; }
    public string Audience { get; set; }
    public string Issuer { get; set; }
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TokenData(IConfiguration config, IHttpContextAccessor httpContextAccessor)
    {
        Key = config["Token:Key"]!;
        Audience = config["Token:Audience"]!;
        Issuer = config["Token:Issuer"]!;
        _httpContextAccessor = httpContextAccessor;
    }
    public string? CurrentTenantId => 
        _httpContextAccessor.HttpContext?.User?.FindFirst("TenantId")?.Value;
}
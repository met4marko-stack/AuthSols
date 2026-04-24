using Microsoft.Extensions.Configuration;

namespace AuthModule.Services;

public class TokenData
{
    public string Key { get; set; }
    public string Audience { get; set; }
    public string Issuer { get; set; }

    public TokenData(IConfiguration config)
    {
        Key = config["Token:Key"]!;
        Audience = config["Token:Audience"]!;
        Issuer = config["Token:Issuer"]!;
    }
}
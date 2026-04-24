using AuthModule.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using AuthModule;
using AuthModule.Services;

namespace AuthModule.Extensions;

public static class AuthModuleExtensions
{
    public static IServiceCollection AddAuthModuleSetup(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthModule(); 

        var connectionString = configuration.GetConnectionString("SqlServerConnection");
        services.AddDbContext<AuthDbContext>(opt =>
        {
            opt.UseSqlServer(connectionString, sqlOpts =>
            {
                sqlOpts.MigrationsHistoryTable("__EFMigrationsHistory_Auth");
                sqlOpts.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);        
                sqlOpts.CommandTimeout(60);
            });
        });

        services.AddSingleton<TokenData>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Token:Issuer"],
                    ValidAudience = configuration["Token:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Token:Key"]!))
                };
            });

        services.AddControllers()
            .AddApplicationPart(typeof(AuthModule.Controllers.AuthController).Assembly);

        return services;
    }
}
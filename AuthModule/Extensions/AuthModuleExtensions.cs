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
        services.AddAuthModule(configuration); 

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

        services.AddControllers()
            .AddApplicationPart(typeof(AuthModule.Controllers.AuthController).Assembly);

        return services;
    }
}
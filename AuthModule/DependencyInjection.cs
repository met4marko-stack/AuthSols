using AuthModule.Repositories;
using AuthModule.Repositories.Interfaces;
using AuthModule.Services;
using AuthModule.Services.Interfaces;
using AuthModule.Data;
using AuthModule.Middleware;
using AuthModule.Profiles; 
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AuthModule;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. AutoMapper y Repositorios
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // 2. Servicios de Negocio
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<SeedDataService>();

        // 3. Infraestructura de Tenants
        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        // Usamos la configuración inyectada para la BD de Tenants
        services.AddDbContext<TenantDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("TenantConnection")));

        services.AddScoped<ITenantConnectionAccessor, TenantConnectionAccessor>();
        services.AddScoped<ITenantService, TenantService>();

        // 4. Utilidades
        services.AddSingleton<TokenData>();

        // 5. Configuración de Autenticación JWT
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
                        Encoding.UTF8.GetBytes(configuration["Token:Key"] ?? "ClaveSuperSecretaDeRespaldoDeMasDe32Caracteres"))
                };
            });

        return services;
    }

    public static IApplicationBuilder UseAuthTenantModule(this IApplicationBuilder app)
    {
        app.UseMiddleware<TenantResolutionMiddleware>();
        return app;
    }
}
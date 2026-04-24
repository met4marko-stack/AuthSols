using AuthModule.Repositories;
using AuthModule.Repositories.Interfaces;
using AuthModule.Services;
using AuthModule.Services.Interfaces;

namespace AuthModule.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // services.AddScoped<TokenData>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<IEmailVerificationService, EmailVerificationService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserRoleService, UserRoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserSessionService, UserSessionService>();

            // Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Shared
            // services.AddScoped<UserRegistrationManager>();
            return services;
        }
    }
}
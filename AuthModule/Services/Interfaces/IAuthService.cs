using AuthModule.Dtos;
using AuthModule.Models;

namespace AuthModule.Services;

public interface IAuthService
{
    Task<User> ValidateUserCredentials(string usernameOrEmail, string password);
    Task<AuthenticationDataDto> GenerateAuthenticationToken(User user, string tenantId);
    Task<bool> RegisterUser(UserForRegisterDto userDto);
}
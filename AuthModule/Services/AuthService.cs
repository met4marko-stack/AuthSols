using AuthModule.Models;
using AuthModule.Dtos;
using AuthModule.Models.Templates;
using AuthModule.Repositories.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AuthModule.Services;

public class AuthService : IAuthService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly TokenData _tokenData;

    public AuthService(IGenericRepository<User> userRepository, IUnitOfWork unitOfWork, IMapper mapper, TokenData tokenData)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tokenData = tokenData;
    }

    public async Task<User> ValidateUserCredentials(string usernameOrEmail, string password)
    {
        var user = await _userRepository.AsQueryable()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);

        if (user == null) return null;

        if (!ValidatePassword.VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt))
            return null;

        return user;
    }

    public async Task<AuthenticationDataDto> GenerateAuthenticationToken(User user, string tenantId)
    {
        var userDetails = new UserForDetailedDto {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Name = user.Name,
            TenantId = tenantId, // SE MAPEA AQUÍ
            Menus = user.UserRoles.Select(ur => new GetsystemRolDto {
                Id = ur.RolId,
                Name = ur.Rol.Name,
                Permissions = ur.Permissions 
            }).ToList()
        };

        return await AuthenticationData.AuthenticationDataUser(userDetails, _tokenData);
    }

    public async Task<bool> RegisterUser(UserForRegisterDto userDto)
    {
        ValidatePassword.CreatePasswordHash(userDto.Password, out byte[] hash, out byte[] salt);

        var user = _mapper.Map<User>(userDto);
        
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        user.Status = UserStatus.Active;
        user.LastActive = DateTime.UtcNow;
        user.Nationality = "No especificada";
        user.Occupation = "No especificada";
        user.GoogleId = string.Empty;

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync(); 
            await _unitOfWork.CommitAsync();    
            return true;
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackAsync(); 
            return false;
        }
    }
}
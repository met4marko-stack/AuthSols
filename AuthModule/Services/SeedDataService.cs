using AuthModule.Models;
using AuthModule.Models.Templates;
using AuthModule.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Reflection;

namespace AuthModule.Services;

public class SeedDataService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<Rol> _roleRepository;
    private readonly IGenericRepository<UserRol> _userRoleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _hostEnvironment;
    private readonly ILogger<SeedDataService> _logger;

    public SeedDataService(
        IGenericRepository<User> userRepository,
        IGenericRepository<Rol> roleRepository,
        IGenericRepository<UserRol> userRoleRepository,
        IUnitOfWork unitOfWork,
        IConfiguration configuration,
        IHostEnvironment hostEnvironment,
        ILogger<SeedDataService> logger)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _userRoleRepository = userRoleRepository;
        _unitOfWork = unitOfWork;
        _configuration = configuration;
        _hostEnvironment = hostEnvironment;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        _logger.LogInformation("SeedAsync started. EnableSeed config: {EnableSeed}", _configuration["ProjectSettings:EnableSeed"]);
        
        var enableSeed = _configuration["ProjectSettings:EnableSeed"];
        if (enableSeed?.ToLower() != "true")
        {
            _logger.LogWarning("Seed not enabled.");
            return;
        }

        // MAGIA DE ARQUITECTURA: Leer el archivo incrustado en la .dll
        var assembly = Assembly.GetExecutingAssembly();
        // El nombre del recurso se forma con: NombreDelProyecto.Carpeta.Subcarpeta.Archivo.extension
        var resourceName = "AuthModule.Configuration.DataSeed.NOXUN.NOXUNSeed.json";

        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            _logger.LogError("No se pudo encontrar el archivo Seed incrustado: {ResourceName}", resourceName);
            return;
        }

        using StreamReader reader = new StreamReader(stream);
        var jsonContent = await reader.ReadToEndAsync();

        var seedData = JsonSerializer.Deserialize<SeedJsonModel>(jsonContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (seedData?.Users == null)
            return;

        foreach (var userSeed in seedData.Users)
        {
            var existingUser = await _userRepository.AsQueryable()
                .FirstOrDefaultAsync(u => u.Username == userSeed.Username);

            if (existingUser != null)
                continue;

            var roleData = new List<(int RoleId, List<string> Permissions)>();

            foreach (var roleSeed in userSeed.Roles)
            {
                var existingRole = await _roleRepository.AsQueryable()
                    .FirstOrDefaultAsync(r => r.Name == roleSeed.Name);

                int roleId;
                if (existingRole != null)
                {
                    roleId = existingRole.Id;
                }
                else
                {
                    var newRole = new Rol
                    {
                        Title = roleSeed.Title,
                        Name = roleSeed.Name,
                        Description = roleSeed.Description,
                        Status = roleSeed.Status,
                        Icon = roleSeed.Icon,
                        IsMenu = roleSeed.IsMenu,
                        Path = roleSeed.Path,
                        PermissionsRef = roleSeed.PermissionsRef,
                        RolParentId = null
                    };

                    await _roleRepository.AddAsync(newRole);
                    await _unitOfWork.SaveChangesAsync();
                    roleId = newRole.Id;
                }

                roleData.Add((roleId, roleSeed.Permissions ?? new List<string> { "*" }));
            }

            ValidatePassword.CreatePasswordHash(userSeed.Password, out byte[] hash, out byte[] salt);

            var user = new User
            {
                Username = userSeed.Username,
                Email = userSeed.Email,
                Name = userSeed.Name,
                FatherName = userSeed.FatherName ?? "",
                MotherName = userSeed.MotherName ?? "",
                Ci = userSeed.Ci ?? "0000000",
                Status = UserStatus.Active,
                LastActive = DateTime.UtcNow,
                GoogleId = string.Empty,
                BirthDate = new DateOnly(2000, 1, 1),
                Nationality = userSeed.Nationality ?? "Boliviana",
                Occupation = userSeed.Occupation ?? "Usuario",
                PasswordHash = hash,
                PasswordSalt = salt
            };

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            foreach (var data in roleData)
            {
                var permissionsJson = JsonSerializer.Serialize(data.Permissions);
                var userRole = new UserRol
                {
                    UserId = user.Id,
                    RolId = data.RoleId,
                    BranchId = null,
                    Permissions = permissionsJson
                };

                await _userRoleRepository.AddAsync(userRole);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }

    private class SeedJsonModel
    {
        public ProjectSettingsModel ProjectSettings { get; set; }
        public List<UserSeedModel> Users { get; set; }
        public List<RolSeedModel> Roles { get; set; }
        public List<BranchSeedModel> Branches { get; set; }
    }

    private class ProjectSettingsModel
    {
        public string Identifier { get; set; }
        public string SeedDataPath { get; set; }
    }

    private class UserSeedModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string Ci { get; set; }
        public string Password { get; set; }
        public string Nationality { get; set; }
        public string Occupation { get; set; }
        public List<RolSeedModel> Roles { get; set; }
    }

    private class RolSeedModel
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Icon { get; set; }
        public bool IsMenu { get; set; }
        public string Path { get; set; }
        public string PermissionsRef { get; set; }
        public List<string> Permissions { get; set; }
    }

    private class BranchSeedModel
    {
        public string Name { get; set; }
        public string Place { get; set; }
        public int PhoneNumber { get; set; }
        public int BranchCode { get; set; }
    }
}
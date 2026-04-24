using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace AuthModule.Dtos;

public class UserForLoginDto
{
    [Required] public string UsernameOrEmail { get; set; } = default!;
    [Required] public string Password { get; set; } = default!;
    [Required] public string TenantId { get; set; } = default!;
}

public class AuthenticationDataDto
{
    public string Token { get; set; } = default!;
    public UserForDetailedDto User { get; set; } = default!;
}

public class UserForDetailedDto
{
    public int Id { get; set; }
    public string Username { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string RolName { get; set; } = default!;
    public string TenantId { get; set; } = default!;
    public List<GetsystemRolDto> Menus { get; set; } = new();
}

public class GetsystemRolDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Permissions { get; set; } = default!; 
}

public class UserForRegisterDto
{
    [Required] public string Username { get; set; } = default!;
    [Required] [StringLength(32, MinimumLength = 4)] public string Password { get; set; } = default!;
    [Required] [EmailAddress] public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string FatherLastName { get; set; } = default!;
    public string MotherLastName { get; set; } = default!;
    public string Ci { get; set; } = default!;
}
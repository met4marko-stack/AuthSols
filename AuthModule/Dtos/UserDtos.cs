using AuthModule.Models.Templates;
namespace AuthModule.Dtos;

public class UserGetDto
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string Status { get; set; }
    
    public List<UserRoleDetailDto> Roles { get; set; }
}

public class UserRoleDetailDto
{
    public int RolId { get; set; }
    public string RoleName { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; }
    public List<string> Permissions { get; set; }
}

public class UserUpdateDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string FatherLastName { get; set; }
    public string MotherLastName { get; set; }
    public string Ci { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Nationality { get; set; }
    public string Occupation { get; set; }
}

public class ChangeUserStatusDto
{
    public int Id { get; set; }
    public UserStatus Status { get; set; }
}
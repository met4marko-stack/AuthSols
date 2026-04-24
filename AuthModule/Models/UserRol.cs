using AuthModule.Models.Templates;

namespace AuthModule.Models;

public class UserRol : Params
{
    public string Permissions { get; set; } 
    public int UserId { get; set; }
    public User User { get; set; }
    public int RolId { get; set; }
    public Rol Rol { get; set; }

    public int? BranchId { get; set; }
    public Branch Branch { get; set; }
}
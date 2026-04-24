using System.Collections.Generic;
using AuthModule.Models.Templates;

namespace AuthModule.Models;

public class Rol : Params
{
    public string Title { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public string Icon { get; set; }
    public bool IsMenu { get; set; }
    public string Path { get; set; }
    public string PermissionsRef { get; set; }

    public Rol ParentRol { get; set; }
    public int? RolParentId { get; set; }
    
    public virtual ICollection<Rol> ChildRoles { get; set; } 
    public virtual ICollection<UserRol> UserRoles { get; set; } 
}
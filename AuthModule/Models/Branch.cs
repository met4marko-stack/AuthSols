using System.Collections.Generic;
using AuthModule.Models.Templates;

namespace AuthModule.Models;

public class Branch : Params
{
    public string Name { get; set; }
    public string Place { get; set; }
    public int PhoneNumber { get; set; }
    public bool Status { get; set; }
    public int BranchCode { get; set; }

    // Propiedad de navegación
    public virtual ICollection<UserRol> UserRoles { get; set; }
}
namespace AuthModule.Dtos;

public class RoleGetDto
{
    public int Id { get; set; } 
    public string Title { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public string Icon { get; set; }
    public bool IsMenu { get; set; }
    public string Path { get; set; }
    public string PermissionsRef { get; set; }
    public int? RolParentId { get; set; }
}

public class RoleCreateDto
{
    public string Title { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public string Icon { get; set; }
    public bool IsMenu { get; set; }
    public string Path { get; set; }
    public string PermissionsRef { get; set; }
    public int? RolParentId { get; set; }
}

public class RoleUpdateDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public string Icon { get; set; }
    public bool IsMenu { get; set; }
    public string Path { get; set; }
    public string PermissionsRef { get; set; }
    public int? RolParentId { get; set; }
}

public class AssignRoleDto
{
    public int UserId { get; set; }
    public int RolId { get; set; }
    public int BranchId { get; set; }
    public List<string> Permissions { get; set; }
}
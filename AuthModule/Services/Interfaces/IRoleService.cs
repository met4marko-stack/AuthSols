using AuthModule.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AuthModule.Services.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleGetDto>> GetAllRolesAsync();
        Task<RoleGetDto> GetRoleByIdAsync(int id);

        Task<bool> CreateRoleAsync(RoleCreateDto dto);
        Task<bool> UpdateRoleAsync(RoleUpdateDto dto);
        Task<bool> DeleteRoleAsync(int id);

        // Asignaciones
        Task<bool> AssignRoleToUserAsync(AssignRoleDto dto);
        Task<bool> RemoveRoleFromUserAsync(int userId, int rolId, int branchId);

    }
}
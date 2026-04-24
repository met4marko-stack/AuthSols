using AuthModule.Dtos;
using AuthModule.Dtos.Pagination;
using AuthModule.Models.Templates;
namespace AuthModule.Services;

public interface IUserService
{
    Task<PaginatedResponseDto<UserGetDto>> GetAllUsersAsync(PaginationParamsDto paginationParams);
    Task<UserGetDto> GetUserByIdAsync(int id);
    Task<bool> UpdateUserAsync(UserUpdateDto dto);
    Task<bool> ChangeUserStatusAsync(int id, UserStatus status);
}
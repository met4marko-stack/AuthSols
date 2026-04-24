using AuthModule.Dtos;
using AuthModule.Dtos.Pagination;
using AuthModule.Extensions;
using AuthModule.Models;
using AuthModule.Repositories.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthModule.Models.Templates;

namespace AuthModule.Services;

public class UserService : IUserService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IGenericRepository<User> userRepository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResponseDto<UserGetDto>> GetAllUsersAsync(PaginationParamsDto paginationParams)
{
    var query = _userRepository.AsQueryable()
        .Include(u => u.UserRoles).ThenInclude(ur => ur.Rol)
        .Include(u => u.UserRoles).ThenInclude(ur => ur.Branch)
        .AsNoTracking();

    var (filteredQuery, totalRecords) = query.ApplyFilters(paginationParams);

    var users = await filteredQuery.ToListAsync();

    return new PaginatedResponseDto<UserGetDto>
    {
        Items = _mapper.Map<List<UserGetDto>>(users),
        TotalRecords = totalRecords,
        CurrentPage = paginationParams.Page,
        TotalPages = (int)Math.Ceiling(totalRecords / (double)paginationParams.PageSize)
    };
}

    public async Task<UserGetDto> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.AsQueryable()
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Rol)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Branch)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return null;

        return _mapper.Map<UserGetDto>(user);
    }
    public async Task<bool> UpdateUserAsync(UserUpdateDto dto)
    {
        var user = await _userRepository.GetByIdAsync(dto.Id);
        if (user == null) return false;

        _mapper.Map(dto, user);

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            _userRepository.Update(user);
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

    public async Task<bool> ChangeUserStatusAsync(int id, UserStatus status)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        user.Status = status;

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            _userRepository.Update(user);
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
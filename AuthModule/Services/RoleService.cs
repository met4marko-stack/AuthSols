using AuthModule.Dtos;
using AuthModule.Models;
using AuthModule.Repositories.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthModule.Services.Interfaces;

namespace AuthModule.Services
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Rol> _roleRepository;
        private readonly IGenericRepository<UserRol> _userRoleRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RoleService(
            IGenericRepository<Rol> roleRepository,
            IGenericRepository<UserRol> userRoleRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _roleRepository = roleRepository;
            _userRoleRepository = userRoleRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleGetDto>> GetAllRolesAsync()
        {
            var roles = await _roleRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RoleGetDto>>(roles);
        }

        public async Task<RoleGetDto> GetRoleByIdAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return null;
            return _mapper.Map<RoleGetDto>(role);
        }

        public async Task<bool> CreateRoleAsync(RoleCreateDto dto)
        {
            var role = _mapper.Map<Rol>(dto);

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _roleRepository.AddAsync(role);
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

        public async Task<bool> UpdateRoleAsync(RoleUpdateDto dto)
        {
            var role = await _roleRepository.GetByIdAsync(dto.Id);
            if (role == null) return false;

            _mapper.Map(dto, role);

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                _roleRepository.Update(role);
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

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return false;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                _roleRepository.Delete(role);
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

        // --- ASIGNACIÓN DE ROLES A USUARIOS ---

        public async Task<bool> AssignRoleToUserAsync(AssignRoleDto dto)
        {
            var userRole = _mapper.Map<UserRol>(dto);

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _userRoleRepository.AddAsync(userRole);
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

        public async Task<bool> RemoveRoleFromUserAsync(int userId, int rolId, int branchId)
        {
            var userRole = await _userRoleRepository.AsQueryable()
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RolId == rolId && ur.BranchId == branchId);

            if (userRole == null) return false;

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                _userRoleRepository.Delete(userRole);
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
}
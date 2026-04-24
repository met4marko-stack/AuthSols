using AuthModule.Models;
using AuthModule.Dtos;
using AutoMapper;

namespace AuthModule.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserForRegisterDto, User>()
            .ForMember(dest => dest.FatherName, opt => opt.MapFrom(src => src.FatherLastName))
            .ForMember(dest => dest.MotherName, opt => opt.MapFrom(src => src.MotherLastName));

        CreateMap<User, UserForDetailedDto>();

        // Mapeos de Roles
        CreateMap<Rol, RoleGetDto>();
        CreateMap<RoleCreateDto, Rol>();
        CreateMap<RoleUpdateDto, Rol>();

        // Mapeo para asignar rol a usuario
        CreateMap<AssignRoleDto, UserRol>();
        CreateMap<AssignRoleDto, UserRol>()
            .ForMember(dest => dest.Permissions,
                    opt => opt.MapFrom(src => string.Join(",", src.Permissions)));

        // Mapeo de User
        CreateMap<User, UserGetDto>()
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UserRoles));
        CreateMap<UserUpdateDto, User>()
            .ForMember(dest => dest.FatherName, opt => opt.MapFrom(src => src.FatherLastName))
            .ForMember(dest => dest.MotherName, opt => opt.MapFrom(src => src.MotherLastName));

        // Mapeo de UserRol
        CreateMap<UserRol, UserRoleDetailDto>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Rol.Name))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
            .ForMember(dest => dest.Permissions,
                    opt => opt.MapFrom(src => src.Permissions.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()));
    }
}
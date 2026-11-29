using Auth.Application.DTOs;
using Auth.Domain.Entities;
using AutoMapper;

namespace Auth.Application.Common.Mappings;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserResponse>()
            .ForCtorParam(nameof(UserResponse.Id), opt => opt.MapFrom(src => src.Id))
            .ForCtorParam(nameof(UserResponse.EmailConfirmed), opt => opt.MapFrom(src => src.EmailConfirmed))
            .ForCtorParam(nameof(UserResponse.Role), opt => opt.MapFrom(src => src.Role.Name))
            .ForCtorParam(nameof(UserResponse.Permissions),
                opt => opt.MapFrom(src => src.Role.Permissions.Select(p => p.Name).ToList()));
    }
}

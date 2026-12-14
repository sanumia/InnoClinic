using AutoMapper;
using Profiles.Application.DTOs.Receptionists;
using Profiles.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Mappings;

public class ReceptionistMappingProfile : Profile
{
    public ReceptionistMappingProfile()
    {
        CreateMap<Receptionist, ReceptionistDto>();

        CreateMap<ReceptionistRequestDto, Receptionist>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.AccountId, opt => opt.Ignore())
            .ForMember(d => d.Status, opt => opt.Ignore())
            .ForMember(d => d.LastName, opt => opt.MapFrom(s => s.LastName.Trim()))
            .ForMember(d => d.FirstName, opt => opt.MapFrom(s => s.FirstName.Trim()))
            .ForMember(d => d.MiddleName, opt => opt.MapFrom(s => s.MiddleName != null ? s.MiddleName.Trim() : null))
            .ForMember(d => d.PhotoUrl, opt => opt.MapFrom(s => s.PhotoUrl != null ? s.PhotoUrl.Trim() : null));

        CreateMap<CreateReceptionistDto, Receptionist>()
            .IncludeBase<ReceptionistRequestDto, Receptionist>()
            .ForMember(d => d.AccountId, opt => opt.MapFrom(s => s.AccountId));
    }
}

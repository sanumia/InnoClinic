using AutoMapper;
using Profiles.Application.DTOs.Doctors;
using Profiles.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Mappings;

public class DoctorMappingProfile : Profile
{
    public DoctorMappingProfile()
    {
        CreateMap<DoctorScheduleItem, DoctorScheduleItemDto>();

        CreateMap<DoctorScheduleItemDto, DoctorScheduleItem>()
            .ForMember(d => d.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.DoctorId, opt => opt.Ignore())
            .ForMember(d => d.Doctor, opt => opt.Ignore());

        CreateMap<Doctor, DoctorCatalogDto>()
            .ForCtorParam("Schedule", opt => opt.MapFrom(s =>
                s.Schedule
                    .OrderBy(i => i.DayOfWeek)
                    .ThenBy(i => i.StartTime)));

        CreateMap<Doctor, DoctorDetailsDto>()
            .ForCtorParam("Schedule", opt => opt.MapFrom(s =>
                s.Schedule
                    .OrderBy(i => i.DayOfWeek)
                    .ThenBy(i => i.StartTime)));

        CreateMap<DoctorRequestDto, Doctor>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.AccountId, opt => opt.Ignore())
            .ForMember(d => d.Status, opt => opt.Ignore())
            .ForMember(d => d.Schedule, opt => opt.Ignore())
            .ForMember(d => d.LastName, opt => opt.MapFrom(s => s.LastName.Trim()))
            .ForMember(d => d.FirstName, opt => opt.MapFrom(s => s.FirstName.Trim()))
            .ForMember(d => d.MiddleName, opt => opt.MapFrom(s => s.MiddleName != null ? s.MiddleName.Trim() : null))
            .ForMember(d => d.Specialization, opt => opt.MapFrom(s => s.Specialization.Trim()))
            .ForMember(d => d.About, opt => opt.MapFrom(s => s.About != null ? s.About.Trim() : null))
            .ForMember(d => d.PhotoUrl, opt => opt.MapFrom(s => s.PhotoUrl != null ? s.PhotoUrl.Trim() : null));

        CreateMap<CreateDoctorDto, Doctor>()
            .IncludeBase<DoctorRequestDto, Doctor>()
            .ForMember(d => d.AccountId, opt => opt.MapFrom(s => s.AccountId));
    }
}

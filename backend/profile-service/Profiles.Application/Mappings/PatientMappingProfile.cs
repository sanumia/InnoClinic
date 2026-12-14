using AutoMapper;
using Profiles.Application.DTOs.Patients;
using Profiles.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.Mappings;

public class PatientMappingProfile : Profile
{
    public PatientMappingProfile()
    {
        CreateMap<Patient, PatientDto>();

        CreateMap<PatientRequestDto, Patient>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.AccountId, opt => opt.Ignore())
            .ForMember(d => d.Status, opt => opt.Ignore())
            .ForMember(d => d.LastName, opt => opt.MapFrom(s => s.LastName.Trim()))
            .ForMember(d => d.FirstName, opt => opt.MapFrom(s => s.FirstName.Trim()))
            .ForMember(d => d.MiddleName, opt => opt.MapFrom(s => s.MiddleName != null ? s.MiddleName.Trim() : null))
            .ForMember(d => d.Phone, opt => opt.MapFrom(s => s.Phone.Trim()))
            .ForMember(d => d.ContactEmail, opt => opt.MapFrom(s => s.ContactEmail != null ? s.ContactEmail.Trim() : null))
            .ForMember(d => d.PhotoUrl, opt => opt.MapFrom(s => s.PhotoUrl != null ? s.PhotoUrl.Trim() : null));
    }
}

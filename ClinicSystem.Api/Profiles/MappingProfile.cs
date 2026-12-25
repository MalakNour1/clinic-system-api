using AutoMapper;
using ClinicSystem.Api.DTOs.ClinicDTOs;
using ClinicSystem.Api.Models;

namespace ClinicSystem.Api.Profiles;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        MapClinic();
    }

    private void MapClinic()
    {
        CreateMap<ClinicDto, Clinic>();
        CreateMap<Clinic, ClinicDto>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>();
    }
    
}
using AutoMapper;
using ClinicSystem.Api.DTOs.ClinicDTOs;
using ClinicSystem.Api.DTOs.DoctorDTOs;
using ClinicSystem.Api.Models;
using ClinicSystem.Api.Models.Enums;

namespace ClinicSystem.Api.Profiles;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        MapClinic();
        MapDoctor();
    }

    private void MapClinic()
    {
        CreateMap<ClinicDto, Clinic>();
        CreateMap<Clinic, ClinicDto>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>();
    }

    private void MapDoctor()
    {
        // Entity -> DoctorDto (Response): Enum -> string
        CreateMap<Doctor, DoctorDto>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.ToString()))
            .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));

        // CreateDoctorDto -> Entity: string -> Enum
        CreateMap<CreateDoctorDto, Doctor>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => Enum.Parse<Title>(src.Title, ignoreCase: true)));

        // UpdateDoctorDto -> Entity: string -> Enum
        CreateMap<UpdateDoctorDto, Doctor>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => Enum.Parse<Title>(src.Title, ignoreCase: true)));
    }

    
}
using AutoMapper;
using ClinicSystem.Api.DTOs.ClinicDTOs;
using ClinicSystem.Api.Models;
using ClinicSystem.Api.Repositories.Contract;
using ClinicSystem.Api.Services.Contract;

namespace ClinicSystem.Api.Services.Implementation;

public class ClinicService : IClinicService
{
    // Happy-Scenario Based
    private readonly IGenericRepository<Clinic> _clinicRepository;
    private readonly IMapper _mapper;

    public ClinicService(IGenericRepository<Clinic> clinicRepository, IMapper mapper)
    {
        _clinicRepository = clinicRepository;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken ct = default)
    {
        var clinics = await _clinicRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        
    }

    public async Task<ClinicDto?> GetClinicByIdAsync(int id, CancellationToken ct = default)
    {
        var clinic =  await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return null;         // temp validation
        return _mapper.Map<ClinicDto>(clinic);
    }

    public async Task<ClinicDto> CreateClinicAsync(CreateClinicDto dto, CancellationToken ct = default)
    {
        // Success Scenario [name is unique]
        var clinicToCreate = _mapper.Map<Clinic>(dto); // state: detached
        await _clinicRepository.AddAsync(clinicToCreate, ct);
        return _mapper.Map<ClinicDto>(clinicToCreate); 
        
    }

    public async Task<bool> UpdateClinicAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;
        _mapper.Map(dto, clinic); // (source , destination(same obj from db))
        clinic.UpdatedAt = DateTime.Now;
        return await _clinicRepository.UpdateAsync(ct) > 0;
    }

    public async Task<bool> ChangeClinicStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;
        clinic.IsActive = dto.IsActive;
        clinic.UpdatedAt = DateTime.Now;
        return await _clinicRepository.UpdateAsync(ct) > 0;
    }

    public async Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if(clinic is null) return false;
        var result = await _clinicRepository.DeleteAsync(clinic, ct);
        return result > 0;
    }
}
using AutoMapper;
using ClinicSystem.Api.DTOs.DoctorDTOs;
using ClinicSystem.Api.Models;
using ClinicSystem.Api.Repositories.Contract;
using ClinicSystem.Api.Services.Contract;

namespace ClinicSystem.Api.Services.Implementation;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default)
    {
        var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
        return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);
        if (doctor is null) return null;
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = _mapper.Map<Doctor>(dto);
        await _doctorRepository.AddAsync(doctor, ct);
        
        var createdDoctor = await _doctorRepository.GetByIdWithClinicAsync(doctor.Id, ct);
        return _mapper.Map<DoctorDto>(createdDoctor ?? doctor);
    }

    public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        if (doctor is null) return false;
        _mapper.Map(dto, doctor);
        doctor.UpdatedAt = DateTime.UtcNow;
        return await _doctorRepository.UpdateAsync(ct) > 0;
    }

    public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        if (doctor is null) return false;
        return await _doctorRepository.DeleteAsync(doctor, ct) > 0;
    }
}

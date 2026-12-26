using ClinicSystem.Api.DTOs.ClinicDTOs;
using ClinicSystem.Api.DTOs.DoctorDTOs;
using ClinicSystem.Api.Services.Contract;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
    {
        var doctors = await _doctorService.GetAllDoctorsAsync(ct);
        return Ok(doctors);
    }

    [HttpGet("{id:int}")] 
    [ProducesResponseType(StatusCodes.Status200OK)] 
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
    {
        var doctor = await _doctorService.GetDoctorByIdAsync(id, ct);
        return doctor is null ? NotFound() : Ok(doctor);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
    {
        var doctor = await _doctorService.CreateDoctorAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    
    public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct) 
        => await _doctorService.UpdateDoctorAsync(id , dto , ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<IActionResult> Delete(int id, CancellationToken ct) 
        => await  _doctorService.DeleteDoctorAsync(id, ct) ? NoContent() : NotFound();
}